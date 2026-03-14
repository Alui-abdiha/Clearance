using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    [Table("Invoices")]
    public class Invoice
    {
        [Key]
        public int InvoiceID { get; set; }

        [Required]
        [StringLength(50)]
        public string InvoiceNo { get; set; }

        [Required]
        public DateTime InvoiceDate { get; set; } = DateTime.Now;

        public int? QuotationID { get; set; }

        [ForeignKey("QuotationID")]
        public virtual Quotation Quotation { get; set; }

        public int? ClientID { get; set; }

        [ForeignKey("ClientID")]
        public virtual Client Client { get; set; }

        public int? ContainerID { get; set; }

        [ForeignKey("ContainerID")]
        public virtual Container Container { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public decimal SubTotal { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal Discount { get; set; }

        public decimal TotalAmount { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(15);

        public string PaymentTerms { get; set; } = "Net 15";

        public string Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<InvoiceItems> InvoiceItems { get; set; } = new List<InvoiceItems>();
        public virtual ICollection<Receipt> Receipts { get; set; } 
    }
}