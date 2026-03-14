using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    [Table("ShippingLines")]
    public class ShippingLine
    {
        [Key]
        public int ShippingLineID { get; set; }

        [Required]
        [StringLength(100)]
        public string LineName { get; set; }

        public decimal BaseRate { get; set; }

        public decimal? Slab1_Price { get; set; }
        public int? Slab1_Day { get; set; }
        public int? Slab2_Day { get; set; }
        public decimal? Slab2_Price { get; set; }

        public virtual ICollection<Order> Orders { get; set; } = new HashSet<Order>();
    }
}