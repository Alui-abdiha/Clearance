using ClearanceManagementSystem.Models;
using ClearanceManagementSystem.ViewModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Rotativa;


namespace ClearanceManagementSystem.Controllers
{
    public class ReportsController : Controller
    {
        private readonly AppDbContext db = new AppDbContext();

        // GET: Reports/FinancialReports
        public ActionResult FinancialReports()
        {
            return View();
        }

        // GET: Reports/InvoiceReport
        public ActionResult InvoiceReport(DateTime? fromDate, DateTime? toDate, int? clientId, string status)
        {
            var query = db.Invoices
                .Include(i => i.Client)
                .Include(i => i.Quotation)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                var startDate = fromDate.Value.Date;
                query = query.Where(i => i.InvoiceDate >= startDate);
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);
                query = query.Where(i => i.InvoiceDate < endDate);
            }

            if (clientId.HasValue)
            {
                query = query.Where(i => i.ClientID == clientId.Value);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(i => i.Status == status);
            }

            var invoices = query
                .OrderByDescending(i => i.InvoiceDate)
                .ToList();

            ViewBag.Clients = new SelectList(db.Clients.OrderBy(c => c.ClientName).ToList(), "ClientID", "ClientName", clientId);
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");
            ViewBag.Status = status;

            return View(invoices);
        }

        // GET: Reports/ReceiptReport
        public ActionResult ReceiptReport(DateTime? fromDate, DateTime? toDate, string paymentMode)
        {
            var query = db.Receipts
                .Include(r => r.Invoice)
                .Include(r => r.Invoice.Client)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                var startDate = fromDate.Value.Date;
                query = query.Where(r => r.ReceiptDate >= startDate);
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);
                query = query.Where(r => r.ReceiptDate < endDate);
            }

            if (!string.IsNullOrWhiteSpace(paymentMode))
            {
                query = query.Where(r => r.PaymentMode == paymentMode);
            }

            var receipts = query
                .OrderByDescending(r => r.ReceiptDate)
                .ToList();

            ViewBag.PaymentModes = new SelectList(new List<string>
            {
                "Zaad",
                "E-Dahab",
                "Cash",
                "Bank Transfer",
                "Credit Card"
            }, paymentMode);

            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

            return View(receipts);
        }

        // GET: Reports/OutstandingBalanceReport
        public ActionResult OutstandingBalanceReport(DateTime? fromDate, DateTime? toDate, int? clientId)
        {
            var invoicesQuery = db.Invoices
                .Include(i => i.Client)
                .Include(i => i.Receipts)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                var startDate = fromDate.Value.Date;
                invoicesQuery = invoicesQuery.Where(i => i.InvoiceDate >= startDate);
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);
                invoicesQuery = invoicesQuery.Where(i => i.InvoiceDate < endDate);
            }

            if (clientId.HasValue)
            {
                invoicesQuery = invoicesQuery.Where(i => i.ClientID == clientId.Value);
            }

            var data = invoicesQuery
                .ToList()
                .Select(i => new OutstandingBalanceViewModel
                {
                    InvoiceID = i.InvoiceID,
                    InvoiceNo = i.InvoiceNo,
                    ClientName = i.Client != null ? i.Client.ClientName : "N/A",
                    InvoiceDate = i.InvoiceDate,
                    TotalAmount = i.TotalAmount,
                    PaidAmount = i.Receipts != null ? i.Receipts.Sum(r => r.AmountPaid) : 0m,
                    Balance = i.TotalAmount - (i.Receipts != null ? i.Receipts.Sum(r => r.AmountPaid) : 0m),
                    Status = i.Status
                })
                .Where(x => x.Balance > 0)
                .OrderByDescending(x => x.InvoiceDate)
                .ToList();

            ViewBag.Clients = new SelectList(db.Clients.OrderBy(c => c.ClientName).ToList(), "ClientID", "ClientName", clientId);
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

            return View(data);
        }

        // GET: Reports/MonthlyRevenueReport
        public ActionResult MonthlyRevenueReport(int? year)
        {
            int selectedYear = year ?? DateTime.Now.Year;

            var invoices = db.Invoices
                .Where(i => i.InvoiceDate.Year == selectedYear)
                .ToList();

            var receipts = db.Receipts
                .Where(r => r.ReceiptDate.Year == selectedYear)
                .ToList();

            var report = Enumerable.Range(1, 12)
                .Select(month => new MonthlyRevenueViewModel
                {
                    Month = month,
                    MonthName = new DateTime(selectedYear, month, 1).ToString("MMMM"),
                    TotalInvoiced = invoices
                        .Where(i => i.InvoiceDate.Month == month)
                        .Sum(i => (decimal?)i.TotalAmount) ?? 0m,
                    TotalReceived = receipts
                        .Where(r => r.ReceiptDate.Month == month)
                        .Sum(r => (decimal?)r.AmountPaid) ?? 0m
                })
                .ToList();

            foreach (var item in report)
            {
                item.Outstanding = item.TotalInvoiced - item.TotalReceived;
            }

            ViewBag.Year = selectedYear;
            return View(report);
        }

        // GET: Reports/ClientStatementReport
        public ActionResult ClientStatementReport(int? clientId)
        {
            ViewBag.Clients = new SelectList(db.Clients.OrderBy(c => c.ClientName).ToList(), "ClientID", "ClientName", clientId);

            if (!clientId.HasValue)
            {
                return View(new ClientStatementViewModel
                {
                    Invoices = new List<Invoice>(),
                    Receipts = new List<Receipt>()
                });
            }

            var client = db.Clients.Find(clientId.Value);
            if (client == null)
            {
                return HttpNotFound();
            }

            var invoices = db.Invoices
                .Where(i => i.ClientID == clientId.Value)
                .OrderBy(i => i.InvoiceDate)
                .ToList();

            var receipts = db.Receipts
                .Include(r => r.Invoice)
                .Where(r => r.Invoice.ClientID == clientId.Value)
                .OrderBy(r => r.ReceiptDate)
                .ToList();

            var model = new ClientStatementViewModel
            {
                ClientID = client.ClientID,
                ClientName = client.ClientName,
                Invoices = invoices,
                Receipts = receipts,
                TotalInvoiced = invoices.Sum(i => (decimal?)i.TotalAmount) ?? 0m,
                TotalPaid = receipts.Sum(r => (decimal?)r.AmountPaid) ?? 0m
            };

            model.Balance = model.TotalInvoiced - model.TotalPaid;

            return View(model);
        }

        // GET: Reports/PaymentMethodReport
        public ActionResult PaymentMethodReport(DateTime? fromDate, DateTime? toDate)
        {
            var query = db.Receipts.AsQueryable();

            if (fromDate.HasValue)
            {
                var startDate = fromDate.Value.Date;
                query = query.Where(r => r.ReceiptDate >= startDate);
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);
                query = query.Where(r => r.ReceiptDate < endDate);
            }

            var data = query
                .ToList()
                .GroupBy(r => string.IsNullOrWhiteSpace(r.PaymentMode) ? "Not Specified" : r.PaymentMode)
                .Select(g => new PaymentMethodReportViewModel
                {
                    PaymentMode = g.Key,
                    Transactions = g.Count(),
                    TotalAmount = g.Sum(x => x.AmountPaid)
                })
                .OrderByDescending(x => x.TotalAmount)
                .ToList();

            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

            return View(data);
        }
        public ActionResult GeneralFinancialSummary(DateTime? fromDate, DateTime? toDate)
        {
            var invoicesQuery = db.Invoices
                .Include(i => i.Client)
                .Include(i => i.Receipts)
                .AsQueryable();

            var receiptsQuery = db.Receipts
                .Include(r => r.Invoice)
                .Include(r => r.Invoice.Client)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                var startDate = fromDate.Value.Date;
                invoicesQuery = invoicesQuery.Where(i => i.InvoiceDate >= startDate);
                receiptsQuery = receiptsQuery.Where(r => r.ReceiptDate >= startDate);
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);
                invoicesQuery = invoicesQuery.Where(i => i.InvoiceDate < endDate);
                receiptsQuery = receiptsQuery.Where(r => r.ReceiptDate < endDate);
            }

            var invoices = invoicesQuery
                .OrderByDescending(i => i.InvoiceDate)
                .ToList();

            var receipts = receiptsQuery
                .OrderByDescending(r => r.ReceiptDate)
                .ToList();

            var totalInvoiced = invoices.Sum(i => (decimal?)i.TotalAmount) ?? 0m;
            var totalCollected = receipts.Sum(r => (decimal?)r.AmountPaid) ?? 0m;

            var model = new ClearanceManagementSystem.ViewModels.GeneralFinancialSummaryViewModel
            {
                CompanyName = "Centrion Clearance and Forwarding",
                CompanyAddress = "Hargeisa, Somaliland",
                CompanyPhone = "063-0000000",
                CompanyEmail = "info@centrion.com",
                LogoPath = Url.Content("~/Content/img/logo.jpg"),

                ReportTitle = "General Financial Summary Report",
                FromDateText = fromDate.HasValue ? fromDate.Value.ToString("dd/MM/yyyy") : "All",
                ToDateText = toDate.HasValue ? toDate.Value.ToString("dd/MM/yyyy") : "All",
                PrintedDate = DateTime.Now,
                PreparedBy = User != null && User.Identity != null && User.Identity.IsAuthenticated
                    ? User.Identity.Name
                    : "System User",

                TotalInvoices = invoices.Count,
                TotalInvoicedAmount = totalInvoiced,

                TotalReceipts = receipts.Count,
                TotalCollectedAmount = totalCollected,

                OutstandingBalance = totalInvoiced - totalCollected,

                TotalClients = invoices.Select(i => i.ClientID).Distinct().Count(),

                PaidInvoices = invoices.Count(i => i.Status == "Paid"),
                PendingInvoices = invoices.Count(i => i.Status == "Pending"),
                PartialInvoices = invoices.Count(i => i.Status == "Partial"),

                PaymentMethods = receipts
                    .GroupBy(r => string.IsNullOrWhiteSpace(r.PaymentMode) ? "Not Specified" : r.PaymentMode)
                    .Select(g => new ClearanceManagementSystem.ViewModels.PaymentMethodReportViewModel
                    {
                        PaymentMode = g.Key,
                        Transactions = g.Count(),
                        TotalAmount = g.Sum(x => x.AmountPaid)
                    })
                    .OrderByDescending(x => x.TotalAmount)
                    .ToList(),

                RecentInvoices = invoices.Take(10).ToList(),
                RecentReceipts = receipts.Take(10).ToList()
            };

            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

            return View(model);
        }

        public ActionResult GeneralFinancialSummaryPrint(DateTime? fromDate, DateTime? toDate)
        {
            var invoicesQuery = db.Invoices
                .Include(i => i.Client)
                .Include(i => i.Receipts)
                .AsQueryable();

            var receiptsQuery = db.Receipts
                .Include(r => r.Invoice)
                .Include(r => r.Invoice.Client)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                var startDate = fromDate.Value.Date;
                invoicesQuery = invoicesQuery.Where(i => i.InvoiceDate >= startDate);
                receiptsQuery = receiptsQuery.Where(r => r.ReceiptDate >= startDate);
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);
                invoicesQuery = invoicesQuery.Where(i => i.InvoiceDate < endDate);
                receiptsQuery = receiptsQuery.Where(r => r.ReceiptDate < endDate);
            }

            var invoices = invoicesQuery
                .OrderByDescending(i => i.InvoiceDate)
                .ToList();

            var receipts = receiptsQuery
                .OrderByDescending(r => r.ReceiptDate)
                .ToList();

            var totalInvoiced = invoices.Sum(i => (decimal?)i.TotalAmount) ?? 0m;
            var totalCollected = receipts.Sum(r => (decimal?)r.AmountPaid) ?? 0m;

            var model = new ClearanceManagementSystem.ViewModels.GeneralFinancialSummaryViewModel
            {
                CompanyName = "Centrion Clearance and Forwarding",
                CompanyAddress = "Hargeisa, Somaliland",
                CompanyPhone = "063-0000000",
                CompanyEmail = "info@centrion.com",
                LogoPath = Url.Content("~/Content/img/logo.jpg"),

                ReportTitle = "General Financial Summary Report",
                FromDateText = fromDate.HasValue ? fromDate.Value.ToString("dd/MM/yyyy") : "All",
                ToDateText = toDate.HasValue ? toDate.Value.ToString("dd/MM/yyyy") : "All",
                PrintedDate = DateTime.Now,
                PreparedBy = User != null && User.Identity != null && User.Identity.IsAuthenticated
                    ? User.Identity.Name
                    : "System User",

                TotalInvoices = invoices.Count,
                TotalInvoicedAmount = totalInvoiced,

                TotalReceipts = receipts.Count,
                TotalCollectedAmount = totalCollected,

                OutstandingBalance = totalInvoiced - totalCollected,

                TotalClients = invoices.Select(i => i.ClientID).Distinct().Count(),

                PaidInvoices = invoices.Count(i => i.Status == "Paid"),
                PendingInvoices = invoices.Count(i => i.Status == "Pending"),
                PartialInvoices = invoices.Count(i => i.Status == "Partial"),

                PaymentMethods = receipts
                    .GroupBy(r => string.IsNullOrWhiteSpace(r.PaymentMode) ? "Not Specified" : r.PaymentMode)
                    .Select(g => new ClearanceManagementSystem.ViewModels.PaymentMethodReportViewModel
                    {
                        PaymentMode = g.Key,
                        Transactions = g.Count(),
                        TotalAmount = g.Sum(x => x.AmountPaid)
                    })
                    .OrderByDescending(x => x.TotalAmount)
                    .ToList(),

                RecentInvoices = invoices.Take(10).ToList(),
                RecentReceipts = receipts.Take(10).ToList()
            };

            return View("GeneralFinancialSummaryPrint", model);
        }

        public ActionResult DownloadGeneralFinancialSummaryPdf(DateTime? fromDate, DateTime? toDate)
        {
            return new ViewAsPdf("GeneralFinancialSummaryPrint", BuildGeneralFinancialSummaryModel(fromDate, toDate))
            {
                FileName = $"GeneralFinancialSummary_{DateTime.Now:yyyyMMddHHmmss}.pdf",
                PageSize = Rotativa.Options.Size.A4,
                PageOrientation = Rotativa.Options.Orientation.Portrait,
                PageMargins = { Left = 8, Right = 8, Top = 8, Bottom = 8 },
                CustomSwitches = "--print-media-type --enable-local-file-access"
            };
        }

        private ClearanceManagementSystem.ViewModels.GeneralFinancialSummaryViewModel BuildGeneralFinancialSummaryModel(DateTime? fromDate, DateTime? toDate)
        {
            var invoicesQuery = db.Invoices
                .Include(i => i.Client)
                .Include(i => i.Receipts)
                .AsQueryable();

            var receiptsQuery = db.Receipts
                .Include(r => r.Invoice)
                .Include(r => r.Invoice.Client)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                var startDate = fromDate.Value.Date;
                invoicesQuery = invoicesQuery.Where(i => i.InvoiceDate >= startDate);
                receiptsQuery = receiptsQuery.Where(r => r.ReceiptDate >= startDate);
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);
                invoicesQuery = invoicesQuery.Where(i => i.InvoiceDate < endDate);
                receiptsQuery = receiptsQuery.Where(r => r.ReceiptDate < endDate);
            }

            var invoices = invoicesQuery
                .OrderByDescending(i => i.InvoiceDate)
                .ToList();

            var receipts = receiptsQuery
                .OrderByDescending(r => r.ReceiptDate)
                .ToList();

            var totalInvoiced = invoices.Sum(i => (decimal?)i.TotalAmount) ?? 0m;
            var totalCollected = receipts.Sum(r => (decimal?)r.AmountPaid) ?? 0m;

            return new ClearanceManagementSystem.ViewModels.GeneralFinancialSummaryViewModel
            {
                CompanyName = "Centrion Clearance and Forwarding",
                CompanyAddress = "Hargeisa, Somaliland",
                CompanyPhone = "063-0000000",
                CompanyEmail = "info@centrion.com",
                LogoPath = Url.Content("~/Content/img/logo.jpg"),

                ReportTitle = "General Financial Summary Report",
                FromDateText = fromDate.HasValue ? fromDate.Value.ToString("dd/MM/yyyy") : "All",
                ToDateText = toDate.HasValue ? toDate.Value.ToString("dd/MM/yyyy") : "All",
                PrintedDate = DateTime.Now,
                PreparedBy = User != null && User.Identity != null && User.Identity.IsAuthenticated
                    ? User.Identity.Name
                    : "System User",

                TotalInvoices = invoices.Count,
                TotalInvoicedAmount = totalInvoiced,

                TotalReceipts = receipts.Count,
                TotalCollectedAmount = totalCollected,

                OutstandingBalance = totalInvoiced - totalCollected,

                TotalClients = invoices.Select(i => i.ClientID).Distinct().Count(),

                PaidInvoices = invoices.Count(i => i.Status == "Paid"),
                PendingInvoices = invoices.Count(i => i.Status == "Pending"),
                PartialInvoices = invoices.Count(i => i.Status == "Partial"),

                PaymentMethods = receipts
                    .GroupBy(r => string.IsNullOrWhiteSpace(r.PaymentMode) ? "Not Specified" : r.PaymentMode)
                    .Select(g => new ClearanceManagementSystem.ViewModels.PaymentMethodReportViewModel
                    {
                        PaymentMode = g.Key,
                        Transactions = g.Count(),
                        TotalAmount = g.Sum(x => x.AmountPaid)
                    })
                    .OrderByDescending(x => x.TotalAmount)
                    .ToList(),

                RecentInvoices = invoices.Take(10).ToList(),
                RecentReceipts = receipts.Take(10).ToList()
            };
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}