using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    [Table("AccountingTransactions")]
    public class AccountingTransaction
    {
        [Key]
        public int TransactionID { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(20)]
        public string TransactionType { get; set; }   // Income / Expense

        [Required]
        [StringLength(50)]
        public string SourceType { get; set; }        // Receipt / OrderExpense

        public int? SourceId { get; set; }
        public int? OrderId { get; set; }
        public int? InvoiceID { get; set; }

        [Required]
        [StringLength(300)]
        public string Description { get; set; }

        [StringLength(100)]
        public string Category { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [StringLength(50)]
        public string PaymentMethod { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string ReferenceNo { get; internal set; }
    }
}