using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    [Table("QuotationItems")]
    public class QuotationItem
    {
        public QuotationItem()
        {
            Quantity = 1;
            Unit = "Each";
            CreatedAt = DateTime.Now;
        }

        [Key]
        public int QuotationItemID { get; set; }

        [Required]
        public int QuotationID { get; set; }

        [ForeignKey("QuotationID")]
        public virtual Quotation Quotation { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(150)]
        public string Description { get; set; }

        [StringLength(500)]
        public string Characteristics { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        [StringLength(50)]
        public string Unit { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "999999999")]
        [Column(TypeName = "decimal")]
        public decimal UnitPrice { get; set; }

        public DateTime CreatedAt { get; set; }

        [NotMapped]
        public decimal LineTotal => Quantity * UnitPrice;
    }
}