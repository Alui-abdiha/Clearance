using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace ClearanceManagementSystem.Models
{
    [Table("Quotations")]
    public class Quotation
    {
        public Quotation()
        {
            QuotationItems = new List<QuotationItem>();
            QuotationDate = DateTime.Now;
            ValidUntil = DateTime.Now.AddDays(30);
            Status = "Draft";
            CreatedAt = DateTime.Now;
        }

        [Key]
        public int QuotationID { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Reference No")]
        public string ReferenceNo { get; set; }

        [Required]
        [Display(Name = "Quotation Date")]
        public DateTime QuotationDate { get; set; }

        [Required]
        public int? ClientID { get; set; }

        [ForeignKey("ClientID")]
        public virtual Client Client { get; set; }

        public int? ContainerID { get; set; }

        [ForeignKey("ContainerID")]
        public virtual Container Container { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Column(TypeName = "decimal")]
        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }

        [StringLength(50)]
        public string Status { get; set; }

        [Required]
        [Display(Name = "Valid Until")]
        public DateTime ValidUntil { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual ICollection<QuotationItem> QuotationItems { get; set; }

        [NotMapped]
        public int TotalItems => QuotationItems?.Count ?? 0;

        public void CalculateTotal()
        {
            TotalAmount = QuotationItems?.Sum(x => x.LineTotal) ?? 0m;
        }
    }
}