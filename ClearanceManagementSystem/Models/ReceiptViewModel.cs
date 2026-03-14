using System;
using System.ComponentModel.DataAnnotations;

namespace ClearanceManagementSystem.Models
{
    public class ReceiptViewModel
    {
        public int ReceiptID { get; set; }

        [Required(ErrorMessage = "Receipt date is required")]
        [Display(Name = "Receipt Date")]
        [DataType(DataType.Date)]
        public DateTime ReceiptDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Invoice is required")]
        [Display(Name = "Invoice")]
        public int InvoiceID { get; set; }

        [Required(ErrorMessage = "Amount paid is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        [Display(Name = "Amount Paid")]
        public decimal AmountPaid { get; set; }

        [Required(ErrorMessage = "Payment mode is required")]
        [Display(Name = "Payment Mode")]
        public string PaymentMode { get; set; } = "Zaad";

        [Display(Name = "Transaction Reference")]
        public string TransactionReference { get; set; }

        [Display(Name = "Notes")]
        public string Notes { get; set; }

        // Display only properties
        [Display(Name = "Invoice Total")]
        public decimal InvoiceTotal { get; set; }

        [Display(Name = "Previous Payments")]
        public decimal PreviousPayments { get; set; }

        [Display(Name = "Remaining Balance")]
        public decimal RemainingBalance { get; set; }

        [Display(Name = "New Balance")]
        public decimal NewBalance => RemainingBalance - AmountPaid;

        // Display property for receipt identification
        [Display(Name = "Receipt ID")]
        public string DisplayId => ReceiptID > 0 ? $"RCP-{ReceiptID:D4}" : "New Receipt";
    }
}