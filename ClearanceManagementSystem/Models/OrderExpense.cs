using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    [Table("OrderExpenses")]
    public class OrderExpense
    {
        [Key]
        public int OrderExpenseID { get; set; }

        [Required]
        public int OrderId { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [Required]
        [StringLength(100)]
        public string ExpenseCategory { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        [StringLength(50)]
        public string PaymentMethod { get; set; }

        [StringLength(100)]
        public string ReferenceNo { get; set; }

        [DataType(DataType.Date)]
        public DateTime ExpenseDate { get; set; } = DateTime.Now;

        [StringLength(150)]
        public string PaidTo { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Paid";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string ReceiptFilePath { get; set; }
        public string ReceiptFileName { get; set; }

        public virtual ICollection<ExpenseAttachment> Attachments { get; set; }
    }
}