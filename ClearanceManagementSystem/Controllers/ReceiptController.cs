using ClearanceManagementSystem.Models;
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
                .OrderByDescending(r => r.ReceiptDate)
                .ToList();

            return View(receipts);
        }

        // GET: Receipt/Create
        public ActionResult Create(int? invoiceId)
        {
            // Get unpaid or partially paid invoices
            var unpaidInvoices = _context.Invoices
                .Include(i => i.Client)
                .Where(i => i.Status == "Pending" || i.Status == "Partial")
                .ToList();

            // Create SelectList with proper display
            ViewBag.Invoices = new SelectList(unpaidInvoices.Select(i => new  // Fixed: Changed from 1 => new
            {
                InvoiceID = i.InvoiceID,
                DisplayText = $"{i.InvoiceNo} - {(i.Client != null ? i.Client.ClientName : "No Client")} - ${i.TotalAmount:F2} ({i.Status})"  // Added null check
            }), "InvoiceID", "DisplayText");


            var model = new ReceiptViewModel
            {
                ReceiptDate = DateTime.Now,
                PaymentMode = "Zaad"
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
                    model.AmountPaid = model.RemainingBalance; // Default to full payment
                }
            }

            ViewBag.PaymentModes = new SelectList(new[]
            {
        "Zaad",
        "E-Dahab",
        "Cash",
        "Bank Transfer",
        "Credit Card"
    });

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
                        var receipt = new Receipt
                        {
                            ReceiptDate = model.ReceiptDate,
                            InvoiceID = model.InvoiceID,
                            AmountPaid = model.AmountPaid,
                            PaymentMode = model.PaymentMode,
                            TransactionReference = model.TransactionReference,
                            Notes = model.Notes,
                            Status = "Completed",
                            CreatedAt = DateTime.Now
                        };

                        _context.Receipts.Add(receipt);

                        // Update invoice status if fully paid
                        var invoice = _context.Invoices
                            .Include(i => i.Receipts)
                            .FirstOrDefault(i => i.InvoiceID == model.InvoiceID);

                        if (invoice != null)
                        {
                            var totalPaid = (invoice.Receipts?.Where(r => r.ReceiptID != receipt.ReceiptID).Sum(r => r.AmountPaid) ?? 0) + model.AmountPaid;
                            if (totalPaid >= invoice.TotalAmount)
                            {
                                invoice.Status = "Paid";
                            }
                            else if (totalPaid > 0)
                            {
                                invoice.Status = "Partial";
                            }
                        }

                        _context.SaveChanges();
                        transaction.Commit();

                        TempData["SuccessMessage"] = "Receipt created successfully!";
                        return RedirectToAction("Print", new { id = receipt.ReceiptID, autoPrint = true });
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        ModelState.AddModelError("", "An error occurred while saving: " + ex.Message);
                    }
                }
            }

            // Recalculate balances for redisplay
            if (model.InvoiceID > 0)
            {
                var invoice = _context.Invoices
                    .Include(i => i.Client)
                    .Include(i => i.Receipts)
                    .FirstOrDefault(i => i.InvoiceID == model.InvoiceID);

                if (invoice != null)
                {
                    model.InvoiceTotal = invoice.TotalAmount;
                    model.PreviousPayments = invoice.Receipts?.Where(r => r.ReceiptID != model.ReceiptID).Sum(r => r.AmountPaid) ?? 0;
                    model.RemainingBalance = model.InvoiceTotal - model.PreviousPayments;
                }
            }

            ViewBag.Invoices = new SelectList(_context.Invoices
                .Include(i => i.Client)
                .Where(i => i.Status != "Paid")
                .ToList(), "InvoiceID", "InvoiceInfo", model.InvoiceID);

            ViewBag.PaymentModes = new SelectList(new[]
            {
                "Zaad",
                "E-Dahab",
                "Cash",
                "Bank Transfer",
                "Credit Card"
            }, model.PaymentMode);

            return View(model);
        }

        // GET: Receipt/Print/5
        public ActionResult Print(int id, bool? autoPrint)
        {
            var receipt = _context.Receipts
                .Include(r => r.Invoice)
                .Include(r => r.Invoice.Client)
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