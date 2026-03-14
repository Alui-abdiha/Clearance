using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ClearanceManagementSystem.Models
{
    public class InvoiceViewModel
    {
        public int InvoiceID { get; set; }

        [Required(ErrorMessage = "Invoice number is required")]
        [Display(Name = "Invoice No")]
        public string InvoiceNo { get; set; }

        [Required(ErrorMessage = "Invoice date is required")]
        [Display(Name = "Invoice Date")]
        [DataType(DataType.Date)]
        public DateTime InvoiceDate { get; set; } = DateTime.Now;

        [Display(Name = "Quotation")]
        public int? QuotationID { get; set; }

        [Display(Name = "Client")]
        public int? ClientID { get; set; }

        [Display(Name = "Container")]
        public int? ContainerID { get; set; }

        [Display(Name = "Description")]
        [StringLength(500)]
        public string Description { get; set; }

        [Display(Name = "Sub Total")]
        public decimal SubTotal { get; set; }

        [Display(Name = "Tax Amount")]
        public decimal TaxAmount { get; set; }

        [Display(Name = "Discount")]
        public decimal Discount { get; set; }

        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(15);

        [Display(Name = "Payment Terms")]
        public string PaymentTerms { get; set; } = "Net 15";

        [Display(Name = "Notes")]
        public string Notes { get; set; }

        public List<InvoiceItemViewModel> Items { get; set; } = new List<InvoiceItemViewModel>();
    }

    public class InvoiceItemViewModel
    {
        public int InvoiceItemID { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Details")]
        public string Details { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; } = 1;

        [Display(Name = "Unit")]
        public string Unit { get; set; } = "Each";

        [Required(ErrorMessage = "Unit price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Unit price must be greater than 0")]
        [Display(Name = "Unit Price")]
        public decimal UnitPrice { get; set; }

        [Display(Name = "Total Price")]
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}