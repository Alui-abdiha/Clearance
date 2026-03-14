using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ClearanceManagementSystem.Models
{
    public class QuotationViewModel
    {
        public QuotationViewModel()
        {
            QuotationDate = DateTime.Now;
            ValidUntil = DateTime.Now.AddDays(30);
            Items = new List<QuotationItemViewModel>
            {
                new QuotationItemViewModel()
            };
        }

        [Required(ErrorMessage = "Reference number is required")]
        [Display(Name = "Reference No")]
        public string ReferenceNo { get; set; }

        [Required(ErrorMessage = "Quotation date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Quotation Date")]
        public DateTime QuotationDate { get; set; }

        [Required(ErrorMessage = "Valid until date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Valid Until")]
        public DateTime ValidUntil { get; set; }

        [Required(ErrorMessage = "Please select a client")]
        [Display(Name = "Client")]
        public int ClientID { get; set; }

        [Display(Name = "Container")]
        public int? ContainerID { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public List<QuotationItemViewModel> Items { get; set; }

        public decimal GrandTotal => Items?.Sum(x => x.TotalAmount) ?? 0m;
    }

    public class QuotationItemViewModel
    {
        public QuotationItemViewModel()
        {
            Quantity = 1;
            Unit = "Each";
        }

        [Required(ErrorMessage = "Description is required")]
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Characteristics")]
        public string Characteristics { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public int Quantity { get; set; }

        [Display(Name = "Unit")]
        public string Unit { get; set; }

        [Required(ErrorMessage = "Unit price is required")]
        [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "Unit price must be greater than 0")]
        [Display(Name = "Unit Price")]
        public decimal UnitPrice { get; set; }

        public decimal TotalAmount => Quantity * UnitPrice;
    }
}