using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    [Table("ServiceFees")]
    public class ServiceFee
    {
        [Key]
        public int ServiceFeeID { get; set; }

        [Required]
        [Display(Name = "Service")]
        public int ? ServiceID { get; set; }

        [ForeignKey("ServiceID")]
        public virtual Service Service { get; set; }

        [Required(ErrorMessage = "Container size is required")]
        [Display(Name = "Container Size")]
        [StringLength(20)]
        public string ContainerSize { get; set; }

        [Required(ErrorMessage = "Fee is required")]
        [Range(0, 100000, ErrorMessage = "Fee must be between 0 and 100,000")]
        [Display(Name = "Fee Amount")]
        public double Fee { get; set; }

        [StringLength(500)]
        public string Description { get; set; }
    }
}