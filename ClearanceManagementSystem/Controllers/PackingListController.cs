using ClearanceManagementSystem.Models;
using ClearanceManagementSystem.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ClearanceManagementSystem.Controllers
{
    public class PackingListController : Controller
    {
        private readonly AppDbContext _context = new AppDbContext();
        private readonly PackingListExtractionService _extractService = new PackingListExtractionService();
        private readonly AiPackingListService _aiService = new AiPackingListService();

        public ActionResult Upload()
        {
            return View();
        }

        [HttpGet]
        public async Task<ActionResult> TestAI(string description = "Frozen chicken meat", decimal quantity = 100, string unit = "KG")
        {
            var ai = await _aiService.AnalyzeItemAsync(description, quantity, unit);

            var message =
                "Input Description: " + description + Environment.NewLine +
                "Quantity: " + quantity + Environment.NewLine +
                "Unit: " + unit + Environment.NewLine + Environment.NewLine +
                "Cleaned Description: " + ai.CleanedDescription + Environment.NewLine +
                "Suggested HS Code: " + ai.SuggestedHsCode + Environment.NewLine +
                "Suggested Category: " + ai.SuggestedCategory + Environment.NewLine +
                "Matched Reference Item: " + ai.MatchedReferenceItem + Environment.NewLine +
                "Reference Unit Value: " + (ai.ReferenceUnitValue.HasValue ? ai.ReferenceUnitValue.Value.ToString("N2") : "null") + Environment.NewLine +
                "Estimated Customs Value: " + ai.EstimatedCustomsValue.ToString("N2") + Environment.NewLine +
                "Estimated Tax: " + ai.EstimatedTax.ToString("N2") + Environment.NewLine +
                "Confidence Level: " + ai.ConfidenceLevel + Environment.NewLine +
                "Needs Manual Review: " + ai.NeedsManualReview + Environment.NewLine +
                "AI Advice: " + ai.AiAdvice;

            return Content(message, "text/plain");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Upload(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength == 0)
            {
                ModelState.AddModelError("", "Please select a packing list file.");
                return View();
            }

            var extension = Path.GetExtension(file.FileName)?.ToLower();

            if (extension != ".xlsx" && extension != ".xls" && extension != ".pdf")
            {
                ModelState.AddModelError("", "Only Excel and PDF packing lists are supported.");
                return View();
            }

            var folder = Server.MapPath("~/Uploads/PackingLists");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var fileName = Path.GetFileName(file.FileName);
            var filePath = Path.Combine(folder, fileName);
            file.SaveAs(filePath);

            var upload = new PackingListUpload
            {
                FileName = fileName,
                FilePath = filePath,
                UploadedAt = DateTime.Now,
                Status = "Processing"
            };

            _context.PackingListUploads.Add(upload);
            _context.SaveChanges();

            List<PackingListExtractedRow> extracted;

            if (extension == ".pdf")
            {
                extracted = _extractService.ReadPdf(filePath);
            }
            else
            {
                using (var stream = file.InputStream)
                {
                    stream.Position = 0;
                    extracted = _extractService.ReadExcel(stream);
                }
            }

            foreach (var row in extracted)
            {
                var ai = await _aiService.AnalyzeItemAsync(row.Description, row.Quantity, row.Unit);

                var item = new PackingListItem
                {
                    PackingListUploadId = upload.Id,
                    RawDescription = row.Description,
                    CleanedDescription = ai.CleanedDescription,
                    Quantity = row.Quantity,
                    Unit = row.Unit,
                    HsCode = ai.SuggestedHsCode,
                    CustomsCode = ai.SuggestedCategory,
                    UnitCustomValue = ai.ReferenceUnitValue ?? 0,
                    ImportDutyRate = GetImportDutyRate(ai.SuggestedHsCode, ai.MatchedReferenceItem),
                    CustomsValue = ai.EstimatedCustomsValue,
                    ImportDutyAmount = ai.EstimatedTax,
                    Matched = ai.ReferenceUnitValue.HasValue,
                    NeedsManualReview = ai.NeedsManualReview,
                    AiAdvice = ai.AiAdvice
                };

                _context.PackingListItems.Add(item);
            }

            upload.Status = "Completed";
            _context.SaveChanges();

            return RedirectToAction("Review", new { id = upload.Id });
        }

        public ActionResult Review(int id)
        {
            var upload = _context.PackingListUploads.FirstOrDefault(x => x.Id == id);
            if (upload == null) return HttpNotFound();

            var items = _context.PackingListItems
                .Where(x => x.PackingListUploadId == id)
                .ToList();

            var vm = new PackingListResultViewModel
            {
                UploadId = upload.Id,
                FileName = upload.FileName,
                Items = items,
                TotalItems = items.Count,
                TotalCustomsValue = items.Sum(x => x.CustomsValue),
                TotalImportDuty = items.Sum(x => x.ImportDutyAmount),
                UnmatchedItems = items.Count(x => !x.Matched || x.NeedsManualReview)
            };

            return View(vm);
        }

        private decimal GetImportDutyRate(string hsCode, string matchedItem)
        {
            var refItem = _context.CustomValuationReferences.FirstOrDefault(x =>
                x.HsCode == hsCode || x.ItemName == matchedItem);

            return refItem?.ImportDutyRate ?? 0;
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