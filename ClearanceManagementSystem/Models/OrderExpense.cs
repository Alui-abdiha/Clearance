using System;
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
        public string ExpenseCategory { get; set; }   // Transport, Customs, Port Fee, Documentation, Fuel, etc.

        [Required]
        [StringLength(200)]
        public string Title { get; set; }             // Short name of expense

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        [StringLength(50)]
        public string PaymentMethod { get; set; }     // Cash, Zaad, E-Dahab, Bank

        [StringLength(100)]
        public string ReferenceNo { get; set; }       // Transaction ref

        [DataType(DataType.Date)]
        public DateTime ExpenseDate { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string PaidTo { get; set; }            // Who received payment

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}