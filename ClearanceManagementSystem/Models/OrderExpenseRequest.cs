using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    public class OrderExpenseRequest
    {
        [Key]
        public int OrderExpenseRequestID { get; set; }

        [Required]
        [Display(Name = "Order")]
        public int OrderId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Category")]
        public string Category { get; set; }

        [Required]
        [Column(TypeName = "decimal")]
        [Display(Name = "Amount")]
        public decimal Amount { get; set; }

        [StringLength(500)]
        [Display(Name = "Description")]
        public string Description { get; set; }

        [StringLength(150)]
        [Display(Name = "Requested By")]
        public string RequestedBy { get; set; }

        [Display(Name = "Request Date")]
        public DateTime RequestDate { get; set; }

        [StringLength(50)]
        public string Status { get; set; } // Pending / Approved / Rejected

        [StringLength(150)]
        [Display(Name = "Reviewed By")]
        public string ReviewedBy { get; set; }

        [Display(Name = "Reviewed Date")]
        public DateTime? ReviewedDate { get; set; }

        [StringLength(500)]
        [Display(Name = "Review Note")]
        public string ReviewNote { get; set; }

        public virtual Order Order { get; set; }
    }
}