using ClearanceManagementSystem.Models;
using ClearanceManagementSystem.Services;
using Rotativa;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace ClearanceManagementSystem.Controllers
{
    public class ReceiptController : Controller
    {
        private readonly AppDbContext _context;

        public ReceiptController()
        {
            _context = new AppDbContext();
        }

        // GET: Receipt
        public ActionResult Index()
        {
            var receipts = _context.Receipts
                .Include(r => r.Invoice)
                .Include(r => r.Invoice.Client)
                .Include(r => r.PaymentAccount)
                .OrderByDescending(r => r.ReceiptDate)
                .ToList();

            return View(receipts);
        }

        // GET: Receipt/Create
        public ActionResult Create(int? invoiceId)
        {
            LoadInvoiceDropdown();
            LoadPaymentAccountDropdown();

            var model = new ReceiptViewModel
            {
                ReceiptDate = DateTime.Now
            };

            if (invoiceId.HasValue)
            {
                var invoice = _context.Invoices
                    .Include(i => i.Client)
                    .Include(i => i.Receipts)
                    .FirstOrDefault(i => i.InvoiceID == invoiceId.Value);

                if (invoice != null)
                {
                    model.InvoiceID = invoice.InvoiceID;
                    model.InvoiceTotal = invoice.TotalAmount;
                    model.PreviousPayments = invoice.Receipts?.Sum(r => r.AmountPaid) ?? 0;
                    model.RemainingBalance = model.InvoiceTotal - model.PreviousPayments;
                    model.AmountPaid = model.RemainingBalance;
                }
            }

            return View(model);
        }

        // POST: Receipt/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ReceiptViewModel model)
        {
            if (ModelState.IsValid)
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        var selectedAccount = model.PaymentAccountID.HasValue
                            ? _context.PaymentAccounts.FirstOrDefault(x => x.PaymentAccountID == model.PaymentAccountID.Value)
                            : null;

                        if (model.PaymentAccountID.HasValue && selectedAccount == null)
                        {
                            ModelState.AddModelError("PaymentAccountID", "Selected payment account was not found.");
                            LoadInvoiceDropdown(model.InvoiceID);
                            LoadPaymentAccountDropdown(model.PaymentAccountID);
                            return View(model);
                        }

                        var receipt = new Receipt
                        {
                            ReceiptDate = model.ReceiptDate,
                            InvoiceID = model.InvoiceID,
                            AmountPaid = model.AmountPaid,
                            PaymentMode = selectedAccount != null ? selectedAccount.AccountType : model.PaymentMode,
                            PaymentAccountID = model.PaymentAccountID,
                            TransactionReference = model.TransactionReference,
                            Notes = model.Notes,
                            Status = "Completed",
                            CreatedAt = DateTime.Now
                        };

                        _context.Receipts.Add(receipt);
                        _context.SaveChanges();

                        // Increase selected account balance
                        if (selectedAccount != null)
                        {
                            selectedAccount.CurrentBalance += model.AmountPaid;
                        }

                        _context.AccountingTransactions.Add(new AccountingTransaction
                        {
                            TransactionDate = model.ReceiptDate,
                            TransactionType = "Income",
                            SourceType = "Receipt",
                            SourceId = receipt.ReceiptID,
                            InvoiceID = model.InvoiceID,
                            Description = $"Receipt #{receipt.DisplayId}",
                            Category = "Invoice Payment",
                            Amount = model.AmountPaid,
                            PaymentMethod = selectedAccount != null ? selectedAccount.AccountName : model.PaymentMode,
                            CreatedAt = DateTime.Now
                        });

                        var invoice = _context.Invoices
                            .Include(i => i.Receipts)
                            .FirstOrDefault(i => i.InvoiceID == model.InvoiceID);

                        if (invoice != null)
                        {
                            var totalPaid = invoice.Receipts?.Sum(r => r.AmountPaid) ?? 0;

                            if (totalPaid >= invoice.TotalAmount)
                            {
                                invoice.Status = "Paid";
                            }
                            else if (totalPaid > 0)
                            {
                                invoice.Status = "Partial";
                            }
                            else
                            {
                                invoice.Status = "Pending";
                            }
                        }

                        _context.SaveChanges();
                        transaction.Commit();
                        //var notifier = new NotificationService();
                        //notifier.SendReceiptCreated(receipt.ReceiptID);
                       
                        TempData["SuccessMessage"] = "Receipt created successfully!";
                        return RedirectToAction("Print", new { id = receipt.ReceiptID, autoPrint = true });
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        var message = ex.Message;
                        if (ex.InnerException != null)
                            message += " | " + ex.InnerException.Message;
                        if (ex.InnerException?.InnerException != null)
                            message += " | " + ex.InnerException.InnerException.Message;

                        ModelState.AddModelError("", "An error occurred while saving: " + message);
                    }
                }
            }

            if (model.InvoiceID > 0)
            {
                var invoice = _context.Invoices
                    .Include(i => i.Client)
                    .Include(i => i.Receipts)
                    .FirstOrDefault(i => i.InvoiceID == model.InvoiceID);

                if (invoice != null)
                {
                    model.InvoiceTotal = invoice.TotalAmount;
                    model.PreviousPayments = invoice.Receipts?.Sum(r => r.AmountPaid) ?? 0;
                    model.RemainingBalance = model.InvoiceTotal - model.PreviousPayments;
                }
            }

            LoadInvoiceDropdown(model.InvoiceID);
            LoadPaymentAccountDropdown(model.PaymentAccountID);

            return View(model);
        }

        // GET: Receipt/Print/5
        public ActionResult Print(int id, bool? autoPrint)
        {
            var receipt = _context.Receipts
                .Include(r => r.Invoice)
                .Include(r => r.Invoice.Client)
                .Include(r => r.PaymentAccount)
                .FirstOrDefault(r => r.ReceiptID == id);

            if (receipt == null)
            {
                return HttpNotFound();
            }

            ViewBag.AutoPrint = autoPrint ?? false;
            return View("ReceiptPrint", receipt);
        }

        // GET: Receipt/DownloadPdf/5
        public ActionResult DownloadPdf(int id)
        {
            var receipt = _context.Receipts
                .Include(r => r.Invoice)
                .Include(r => r.Invoice.Client)
                .Include(r => r.PaymentAccount)
                .FirstOrDefault(r => r.ReceiptID == id);

            if (receipt == null)
            {
                return HttpNotFound();
            }

            return new ViewAsPdf("ReceiptPrint", receipt)
            {
                FileName = $"Receipt_{receipt.ReceiptID}_{DateTime.Now:yyyyMMddHHmmss}.pdf",
                PageSize = Rotativa.Options.Size.A4,
                PageOrientation = Rotativa.Options.Orientation.Portrait,
                PageMargins = { Left = 10, Right = 10, Top = 10, Bottom = 10 },
                CustomSwitches = "--print-media-type"
            };
        }

        // AJAX method to get invoice details
        public ActionResult GetInvoiceDetails(int id)
        {
            var invoice = _context.Invoices
                .Include(i => i.Client)
                .Include(i => i.Receipts)
                .FirstOrDefault(i => i.InvoiceID == id);

            if (invoice == null)
            {
                return Json(new { success = false }, JsonRequestBehavior.AllowGet);
            }

            var previousPayments = invoice.Receipts?.Sum(r => r.AmountPaid) ?? 0;
            var remainingBalance = invoice.TotalAmount - previousPayments;

            return Json(new
            {
                success = true,
                invoiceTotal = invoice.TotalAmount,
                previousPayments = previousPayments,
                remainingBalance = remainingBalance
            }, JsonRequestBehavior.AllowGet);
        }

        private void LoadInvoiceDropdown(int? selectedInvoiceId = null)
        {
            var unpaidInvoices = _context.Invoices
                .Include(i => i.Client)
                .Where(i => i.Status == "Pending" || i.Status == "Partial")
                .ToList();

            ViewBag.Invoices = new SelectList(unpaidInvoices.Select(i => new
            {
                InvoiceID = i.InvoiceID,
                DisplayText = $"{i.InvoiceNo} - {(i.Client != null ? i.Client.ClientName : "No Client")} - ${i.TotalAmount:F2} ({i.Status})"
            }), "InvoiceID", "DisplayText", selectedInvoiceId);
        }

        private void LoadPaymentAccountDropdown(int? selectedPaymentAccountId = null)
        {
            var accounts = _context.PaymentAccounts
                .Where(x => x.IsActive)
                .OrderBy(x => x.AccountType)
                .ThenBy(x => x.AccountName)
                .ToList();

            ViewBag.PaymentAccounts = new SelectList(accounts.Select(x => new
            {
                PaymentAccountID = x.PaymentAccountID,
                DisplayText = x.AccountName + " (" + x.AccountType + ") - Balance: $" + x.CurrentBalance
            }), "PaymentAccountID", "DisplayText", selectedPaymentAccountId);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}