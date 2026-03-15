using ClearanceManagementSystem.Models;
using ClearanceManagementSystem.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ClearanceManagementSystem.Controllers
{
    public class TaxController : Controller
    {
        private readonly AppDbContext _context = new AppDbContext();
        private readonly AiPackingListService _aiService = new AiPackingListService();

        // GET: Tax/Calculate
        public ActionResult Calculate()
        {
            var model = new TaxCalculatorModel();
            LoadCategories();
            return View(model);
        }

        // POST: Tax/Calculate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Calculate(TaxCalculatorModel model)
        {
            if (ModelState.IsValid)
            {
                if (!string.IsNullOrWhiteSpace(model.Description))
                {
                    var ai = await _aiService.AnalyzeItemAsync(
                        model.Description,
                        model.Quantity,
                        model.Uom
                    );

                    model.AiSuggestedHsCode = ai.SuggestedHsCode;
                    model.AiCategory = ai.SuggestedCategory;
                    model.MatchedReferenceItem = ai.MatchedReferenceItem;
                    model.ReferenceUnitValue = ai.ReferenceUnitValue;
                    model.ConfidenceLevel = ai.ConfidenceLevel;
                    model.NeedsManualReview = ai.NeedsManualReview;
                    model.AiAdvice = ai.AiAdvice;

                    if (ai.ReferenceUnitValue.HasValue)
                    {
                        model.CifValue = ai.ReferenceUnitValue.Value * model.Quantity;
                    }

                    if (string.IsNullOrWhiteSpace(model.HsCode))
                    {
                        model.HsCode = ai.SuggestedHsCode;
                    }

                    if (string.IsNullOrWhiteSpace(model.ItemCategory))
                    {
                        model.ItemCategory = ai.SuggestedCategory;
                    }
                }

                model.TaxResults = CalculateTaxes(model.CifValue, model.Import);
                model.TotalTaxes = model.TaxResults.Sum(x => x.Value);
                model.TotalPayable = model.CifValue + model.TotalTaxes;

                Session["LastCalculation"] = model;
            }

            LoadCategories();
            return View(model);
        }

        private Dictionary<string, decimal> CalculateTaxes(decimal cifValue, decimal importRate)
        {
            var taxes = new Dictionary<string, decimal>();

            var importDuty = cifValue * importRate;
            var salesTax = cifValue * 0.05m;
            var exciseTax = cifValue * 0.05m;
            var withholdingTax = cifValue * 0.02m;
            var surtax = cifValue * 0.10m;

            taxes.Add("Import Duty", importDuty);
            taxes.Add("Sales Tax", salesTax);
            taxes.Add("Excise Tax", exciseTax);
            taxes.Add("Withholding Tax", withholdingTax);
            taxes.Add("Surtax", surtax);

            return taxes;
        }

        private void LoadCategories()
        {
            ViewBag.Categories = new List<string>
            {
                "Electronics",
                "Machinery",
                "Textiles",
                "Food Items",
                "Chemicals",
                "Vehicles",
                "Construction Materials",
                "Medical Equipment"
            };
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