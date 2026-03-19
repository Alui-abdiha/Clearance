using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    [Table("Receipts")]
    public class Receipt
    {
        [Key]
        public int ReceiptID { get; set; }

        [Required]
        public DateTime ReceiptDate { get; set; } = DateTime.Now;

        [Required]
        public int InvoiceID { get; set; }

        [ForeignKey("InvoiceID")]
        public virtual Invoice Invoice { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal AmountPaid { get; set; }

        [StringLength(50)]
        public string PaymentMode { get; set; } = "Zaad";

        public int? PaymentAccountID { get; set; }

        [ForeignKey("PaymentAccountID")]
        public virtual PaymentAccount PaymentAccount { get; set; }

        [StringLength(100)]
        [Display(Name = "Transaction Reference")]
        public string TransactionReference { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [StringLength(500)]
        public string Notes { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Completed";

        [NotMapped]
        public decimal RemainingBalance => (Invoice?.TotalAmount ?? 0) - AmountPaid;

        [NotMapped]
        public bool IsFullPayment => RemainingBalance <= 0;

        [NotMapped]
        public string DisplayId => $"RCP-{ReceiptID:D4}";
    }
}