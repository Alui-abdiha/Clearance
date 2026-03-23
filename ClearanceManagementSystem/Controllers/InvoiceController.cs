using ClearanceManagementSystem.Models;
using ClearanceManagementSystem.Services;
using Rotativa;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace ClearanceManagementSystem.Controllers
{
    public class InvoiceController : Controller
    {
        private readonly AppDbContext _context;

        public InvoiceController()
        {
            _context = new AppDbContext();
        }

        // GET: Invoice
        public ActionResult Index()
        {
            var invoices = _context.Invoices
                .Include(i => i.Client)
                .Include(i => i.Quotation)
                .OrderByDescending(i => i.InvoiceDate)
                .ToList();

            return View(invoices);
        }

        // GET: Invoice/Details/5
        public ActionResult Details(int id)
        {
            var invoice = _context.Invoices
                .Include(i => i.Client)
                .Include(i => i.Quotation)
                .Include(i => i.Container)
                .Include(i => i.InvoiceItems)
                .FirstOrDefault(i => i.InvoiceID == id);

            if (invoice == null)
            {
                return HttpNotFound();
            }

            return View(invoice);
        }

        private void PopulateViewBags(int? selectedClientId = null, int? selectedQuotationId = null, int? selectedContainerId = null)
        {
            ViewBag.Clients = new SelectList(_context.Clients.ToList(), "ClientID", "ClientName", selectedClientId);
            ViewBag.Quotations = new SelectList(_context.Quotations.ToList(), "QuotationID", "ReferenceNo", selectedQuotationId);
            ViewBag.Containers = new SelectList(_context.Containers.ToList(), "ContainerID", "ContainerNumber", selectedContainerId);
        }

        // Then use it in both actions:
        public ActionResult Create()
        {
            var model = new InvoiceViewModel
            {
                InvoiceNo = GenerateInvoiceNumber(),
                InvoiceDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(15),
                PaymentTerms = "Net 15",
                Items = new List<InvoiceItemViewModel>
        {
            new InvoiceItemViewModel()
        }
            };

            PopulateViewBags(); // Call without selected values
            return View(model);
        }


        // POST: Invoice/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(InvoiceViewModel model)
        {
            if (ModelState.IsValid)
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        // Create invoice object
                        var invoice = new Invoice
                        {
                            InvoiceNo = model.InvoiceNo,
                            InvoiceDate = model.InvoiceDate,
                            QuotationID = model.QuotationID,
                            ClientID = model.ClientID,
                            ContainerID = model.ContainerID,
                            Description = model.Description,
                            DueDate = model.DueDate,
                            PaymentTerms = model.PaymentTerms,
                            Notes = model.Notes,
                            Status = "Pending",
                            CreatedAt = DateTime.Now,
                            InvoiceItems = new List<InvoiceItems>() // initialize list
                        };

                        decimal subTotal = 0;

                        // Add items through navigation property
                        foreach (var itemModel in model.Items)
                        {
                            var item = new InvoiceItems
                            {
                                Description = itemModel.Description,
                                Details = itemModel.Details,
                                Quantity = itemModel.Quantity,
                                Unit = itemModel.Unit,
                                UnitPrice = itemModel.UnitPrice,
                                CreatedAt = DateTime.Now
                            };

                            invoice.InvoiceItems.Add(item);
                            subTotal += item.TotalPrice;
                        }

                        // Calculate totals
                        invoice.SubTotal = subTotal;
                        invoice.TaxAmount = subTotal * 0.10m;
                        invoice.Discount = model.Discount;
                        invoice.TotalAmount = (subTotal + invoice.TaxAmount) - invoice.Discount;

                        // Add everything in one go
                        _context.Invoices.Add(invoice);
                        _context.SaveChanges(); // One save only

                        transaction.Commit();
                        //var notifier = new NotificationService();
                        //notifier.SendInvoiceCreated(invoice.InvoiceID);
                        TempData["SuccessMessage"] = "Invoice created successfully!";
                        return RedirectToAction("Print", new { id = invoice.InvoiceID, autoPrint = true });
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        var message = ex.InnerException?.InnerException?.Message ?? ex.Message;
                        ModelState.AddModelError("", "An error occurred while saving: " + message);

                        // Repopulate dropdowns on exception
                        PopulateViewBags(model.ClientID, model.QuotationID, model.ContainerID);
                        return View(model);
                    }
                }
            }

            // ModelState is invalid - repopulate dropdowns
            PopulateViewBags(model.ClientID, model.QuotationID, model.ContainerID);
            return View(model);
        }


        // GET: Invoice/Print/5
        public ActionResult Print(int id, bool? autoPrint)
        {
            var invoice = _context.Invoices
                .Include(i => i.Client)
                .Include(i => i.Quotation)
                .Include(i => i.Container)
                .Include(i => i.InvoiceItems)
                .FirstOrDefault(i => i.InvoiceID == id);

            if (invoice == null)
            {
                return HttpNotFound();
            }

            ViewBag.AutoPrint = autoPrint ?? false;
            return View("InvoicePrint", invoice);
        }

        // GET: Invoice/DownloadPdf/5
        public ActionResult DownloadPdf(int id)
        {
            var invoice = _context.Invoices
                .Include(i => i.Client)
                .Include(i => i.Quotation)
                .Include(i => i.Container)
                .Include(i => i.InvoiceItems)
                .FirstOrDefault(i => i.InvoiceID == id);

            if (invoice == null)
            {
                return HttpNotFound();
            }

            return new ViewAsPdf("InvoicePrint", invoice)
            {
                FileName = $"Invoice_{invoice.InvoiceNo}_{DateTime.Now:yyyyMMddHHmmss}.pdf",
                PageSize = Rotativa.Options.Size.A4,
                PageOrientation = Rotativa.Options.Orientation.Portrait,
                PageMargins = { Left = 10, Right = 10, Top = 10, Bottom = 10 },
                CustomSwitches = "--print-media-type"
            };
        }

        private string GenerateInvoiceNumber()
        {
            var lastInvoice = _context.Invoices
                .OrderByDescending(i => i.InvoiceID)
                .Select(i => i.InvoiceNo)
                .FirstOrDefault();

            if (string.IsNullOrEmpty(lastInvoice))
            {
                return $"INV-{DateTime.Now:yyyy}-001";
            }

            var parts = lastInvoice.Split('-');
            if (parts.Length == 3 && int.TryParse(parts[2], out int lastNumber))
            {
                return $"INV-{DateTime.Now:yyyy}-{(lastNumber + 1):D3}";
            }

            return $"INV-{DateTime.Now:yyyy}-001";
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