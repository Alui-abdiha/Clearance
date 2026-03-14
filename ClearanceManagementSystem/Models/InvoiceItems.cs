using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    [Table("InvoiceItems")]
    public class InvoiceItems
    {
        [Key]
        public int InvoiceItemID { get; set; }

        public int InvoiceID { get; set; }

        [ForeignKey("InvoiceID")]
        public virtual Invoice Invoice { get; set; }

        [Required]
        [StringLength(100)]
        public string Description { get; set; }

        [StringLength(500)]
        public string Details { get; set; }

        public int Quantity { get; set; } = 1;

        [StringLength(50)]
        public string Unit { get; set; } = "Each";

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice => Quantity * UnitPrice;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}