using ClearanceManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace ClearanceManagementSystem.Controllers
{
    public class TaxController : Controller
    {
        public ActionResult Calculate()
        {
            var model = new TaxCalculatorModel();

            // Populate categories for dropdown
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

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Calculate(TaxCalculatorModel model)
        {
            if (ModelState.IsValid)
            {
                // Calculate taxes (simplified example)
                model.TaxResults = CalculateTaxes(model.CifValue, model.Import);
                model.TotalTaxes = model.TaxResults.Sum(x => x.Value);
                model.TotalPayable = model.CifValue + model.TotalTaxes;
                model.Import = model.Import;

                // Save to session for persistence
                Session["LastCalculation"] = model;
            }

            // Repopulate categories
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

            return View(model);
        }

        private Dictionary<string, decimal> CalculateTaxes(decimal cifValue, decimal Import)
        {
            // Your tax calculation logic here
            var taxes = new Dictionary<string, decimal>
        {
            { "Import Duty", cifValue * Import },           // 10%
            { "Sales", (cifValue * 0.05m)},               // 5%  Duty
            { "Excise Tax", cifValue * 0.05m },          // 5%
            { "Withholding Tax", cifValue * 0.02m },    // 2%
            { "Surtax", cifValue * 0.10m }             // 10%
        };

            return taxes;
        }
    }
}