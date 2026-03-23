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
    public class QuotationController : Controller
    {

        private readonly AppDbContext _context;

        public QuotationController()
        {
            _context = new AppDbContext();
        }

        // GET: Quotation
        public ActionResult Index()
        {
            var quotations = _context.Quotations
                .Include(q => q.Client)
                .Include(q => q.Container)
                .Include(q => q.QuotationItems)
                .OrderByDescending(q => q.QuotationDate)
                .ToList();

            return View(quotations);
        }

        // GET: Quotation/Create
        public ActionResult Create()
        {
            var model = new QuotationViewModel
            {
                ReferenceNo = GenerateReferenceNumber()
            };

            PopulateDropDowns();
            return View(model);
        }

        // POST: Quotation/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(QuotationViewModel model)
        {
            NormalizeModel(model);
            ValidateItems(model);

            if (!ModelState.IsValid)
            {
                PopulateDropDowns(model.ClientID, model.ContainerID);
                return View(model);
            }

            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var quotation = MapToQuotation(model);
                    quotation.CalculateTotal();

                    _context.Quotations.Add(quotation);
                    _context.SaveChanges();

                    transaction.Commit();

                    TempData["SuccessMessage"] = "Quotation created successfully!";
                    return RedirectToAction("Print", new { id = quotation.QuotationID, autoPrint = true });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    var message = ex.InnerException?.InnerException?.Message ?? ex.Message;
                    ModelState.AddModelError("", "An error occurred while saving quotation: " + message);
                }
            }

            PopulateDropDowns(model.ClientID, model.ContainerID);
            return View(model);
        }

        // GET: Quotation/CreateFromCalculation
        [HttpGet]
        public ActionResult CreateFromCalculation(
            int orderId,
            int clientId,
            int containerId,
            decimal totalAmount,
            decimal demurrage,
            decimal storage,
            decimal thc,
            decimal documentation,
            decimal deliveryOrder,
            decimal cuttingFee,
            decimal gatePass,
            int billableDays)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var container = _context.Containers.Find(containerId);

                    var quotation = new Quotation
                    {
                        ReferenceNo = GenerateReferenceNumber(),
                        QuotationDate = DateTime.Now,
                        ValidUntil = DateTime.Now.AddDays(30),
                        ClientID = clientId,
                        ContainerID = containerId,
                        Description = $"Clearance services for container {container?.ContainerNumber} - Order #{orderId}",
                        Status = "Draft",
                        CreatedBy = 1,
                        CreatedAt = DateTime.Now
                    };

                    AddCalculatedItem(quotation, "Demurrage Charges", billableDays, "Days",
                        billableDays > 0 ? Math.Round(demurrage / billableDays, 2) : 0, demurrage > 0);

                    AddCalculatedItem(quotation, "Storage Charges", 1, "Lot", storage, storage > 0);
                    AddCalculatedItem(quotation, "THC Charges", 1, "Lot", thc, thc > 0);
                    AddCalculatedItem(quotation, "Documentation Fee", 1, "Lot", documentation, documentation > 0);
                    AddCalculatedItem(quotation, "Delivery Order", 1, "Lot", deliveryOrder, deliveryOrder > 0);
                    AddCalculatedItem(quotation, "Cutting Fee", 1, "Lot", cuttingFee, cuttingFee > 0);
                    AddCalculatedItem(quotation, "Gate Pass", 1, "Lot", gatePass, gatePass > 0);

                    quotation.CalculateTotal();

                    _context.Quotations.Add(quotation);
                    _context.SaveChanges();

                    transaction.Commit();
                    //var notifier = new NotificationService();
                    //notifier.SendQuotationCreated(quotation.QuotationID);

                    TempData["SuccessMessage"] = "Quotation created successfully from calculation!";
                    return RedirectToAction("Print", new { id = quotation.QuotationID, autoPrint = true });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    TempData["ErrorMessage"] = "Error creating quotation from calculation: " + ex.Message;
                    return RedirectToAction("CalculateFromOrder", "Calculation", new { orderId = orderId });
                }
            }
        }

        // GET: Quotation/Print/5
        public ActionResult Print(int id, bool? autoPrint)
        {
            var quotation = GetQuotationWithDetails(id);
            if (quotation == null)
            {
                return HttpNotFound();
            }

            quotation.CalculateTotal();
            ViewBag.AutoPrint = autoPrint ?? false;
            return View("QuotationPrint", quotation);
        }

        // GET: Quotation/DownloadPdf/5
        public ActionResult DownloadPdf(int id)
        {
            var quotation = GetQuotationWithDetails(id);
            if (quotation == null)
            {
                return HttpNotFound();
            }

            quotation.CalculateTotal();

            return new ViewAsPdf("QuotationPrint", quotation)
            {
                FileName = $"Quotation_{quotation.ReferenceNo}_{DateTime.Now:yyyyMMddHHmmss}.pdf",
                PageSize = Rotativa.Options.Size.A4,
                PageOrientation = Rotativa.Options.Orientation.Portrait,
                PageMargins = { Left = 10, Right = 10, Top = 10, Bottom = 10 },
                CustomSwitches = "--print-media-type"
            };
        }

        private Quotation GetQuotationWithDetails(int id)
        {
            return _context.Quotations
                .Include(q => q.Client)
                .Include(q => q.Container)
                .Include(q => q.QuotationItems)
                .FirstOrDefault(q => q.QuotationID == id);
        }

        private void PopulateDropDowns(int? selectedClientId = null, int? selectedContainerId = null)
        {
            ViewBag.Clients = new SelectList(
                _context.Clients.OrderBy(c => c.ClientName).ToList(),
                "ClientID",
                "ClientName",
                selectedClientId
            );

            ViewBag.Containers = new SelectList(
                _context.Containers.OrderBy(c => c.ContainerNumber).ToList(),
                "ContainerID",
                "ContainerNumber",
                selectedContainerId
            );
        }

        private void NormalizeModel(QuotationViewModel model)
        {
            if (model.Items == null)
            {
                model.Items = new List<QuotationItemViewModel>();
            }

            model.Items = model.Items
                .Where(x => x != null && !string.IsNullOrWhiteSpace(x.Description))
                .ToList();

            foreach (var item in model.Items)
            {
                if (string.IsNullOrWhiteSpace(item.Unit))
                {
                    item.Unit = "Each";
                }
            }
        }

        private void ValidateItems(QuotationViewModel model)
        {
            if (model.Items == null || !model.Items.Any())
            {
                ModelState.AddModelError("", "At least one charge item is required.");
                return;
            }

            for (int i = 0; i < model.Items.Count; i++)
            {
                var item = model.Items[i];

                if (string.IsNullOrWhiteSpace(item.Description))
                {
                    ModelState.AddModelError($"Items[{i}].Description", "Description is required.");
                }

                if (item.Quantity <= 0)
                {
                    ModelState.AddModelError($"Items[{i}].Quantity", "Quantity must be greater than 0.");
                }

                if (item.UnitPrice <= 0)
                {
                    ModelState.AddModelError($"Items[{i}].UnitPrice", "Unit price must be greater than 0.");
                }
            }
        }
        private Quotation MapToQuotation(QuotationViewModel model)
        {
            var quotation = new Quotation
            {
                ReferenceNo = model.ReferenceNo,
                QuotationDate = model.QuotationDate,
                ClientID = model.ClientID,
                ContainerID = model.ContainerID,
                Description = model.Description,
                ValidUntil = model.ValidUntil,
                Status = "Draft",
                CreatedBy = 1,
                CreatedAt = DateTime.Now
            };

            foreach (var item in model.Items)
            {
                quotation.QuotationItems.Add(new QuotationItem
                {
                    Description = item.Description,
                    Characteristics = item.Characteristics,
                    Quantity = item.Quantity,
                    Unit = string.IsNullOrWhiteSpace(item.Unit) ? "Each" : item.Unit,
                    UnitPrice = item.UnitPrice,
                    CreatedAt = DateTime.Now
                });
            }

            return quotation;
        }

        private void AddCalculatedItem(Quotation quotation, string description, int qty, string unit, decimal unitPrice, bool shouldAdd)
        {
            if (!shouldAdd)
            {
                return;
            }

            quotation.QuotationItems.Add(new QuotationItem
            {
                Description = description,
                Quantity = qty,
                Unit = unit,
                UnitPrice = unitPrice,
                CreatedAt = DateTime.Now
            });
        }

        private string GenerateReferenceNumber()
        {
            int year = DateTime.Now.Year;
            string prefix = "QT-" + year + "-";

            var lastReference = _context.Quotations
                .Where(q => q.ReferenceNo != null && q.ReferenceNo.StartsWith(prefix))
                .OrderByDescending(q => q.QuotationID)
                .Select(q => q.ReferenceNo)
                .FirstOrDefault();

            if (string.IsNullOrWhiteSpace(lastReference))
                return $"QT-{year}-001";

            var parts = lastReference.Split('-');

            if (parts.Length == 3 && int.TryParse(parts[2], out int lastNumber))
                return $"QT-{year}-{(lastNumber + 1):D3}";

            return $"QT-{year}-001";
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