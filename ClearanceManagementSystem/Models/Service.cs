using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    [Table("Services")]
    public class Service
    {
        [Key]
        public int ServiceID { get; set; }

        [Required(ErrorMessage = "Service name is required")]
        [StringLength(100, ErrorMessage = "Service name cannot exceed 100 characters")]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required(ErrorMessage = "Base fee is required")]
        [Range(0, 100000, ErrorMessage = "Base fee must be between 0 and 100,000")]
        [Display(Name = "Base Fee")]


        public decimal ? BaseFee { get; set; } = 0m;

        // Navigation property for size-specific fees
        public virtual ICollection<ServiceFee> ServiceFees { get; set; }
    }
}