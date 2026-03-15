using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ClearanceManagementSystem.Models
{
    public class TaxCalculatorModel
    {
        [Required(ErrorMessage = "CIF Value is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "CIF Value must be greater than 0")]
        [Display(Name = "CIF Value (USD)")]
        public decimal CifValue { get; set; }
        public decimal Import { get; set; }
        [Key]
        public int id { set; get; }
        [Display(Name = "Item Category")]
        public string ItemCategory { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; } = 1;

        [Display(Name = "Unit of Measure")]
        public string Uom { get; set; }

        [Display(Name = "Vendor ID")]
        public string Vid { get; set; }

        [Required(ErrorMessage = "Exchange rate is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Exchange rate must be greater than 0")]
        [Display(Name = "Exchange Rate")]
        public decimal ExchangeRate { get; set; } = 1;

        [Display(Name = "HS Code")]
        public string HsCode { get; set; }

        [Display(Name = "Item Description")]
        public string Description { get; set; }

        [Display(Name = "Country of Origin")]
        public string OriginCountry { get; set; }
        public string AiSuggestedHsCode { get; set; }
        public string AiCategory { get; set; }
        public string MatchedReferenceItem { get; set; }
        public decimal? ReferenceUnitValue { get; set; }
        public string ConfidenceLevel { get; set; }
        public bool NeedsManualReview { get; set; }
        public string AiAdvice { get; set; }

        // Results
        public Dictionary<string, decimal> TaxResults { get; set; }
        public decimal TotalTaxes { get; set; }
        public decimal TotalPayable { get; set; }
        public DateTime CalculationDate { get; set; } = DateTime.Now;
    }
}