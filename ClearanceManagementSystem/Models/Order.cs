using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    [Table("Orders")]
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        public int ClientID { get; set; }

        [Required]
        public int BLID { get; set; }

        [Required]
        public int ContainerID { get; set; }

        [Required]
        public int ShippingLineID { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime OrderDate { get; set; }

        [ForeignKey("ClientID")]
        public virtual Client Client { get; set; }

        [ForeignKey("BLID")]
        public virtual BillOfLading BillOfLading { get; set; }

        [ForeignKey("ContainerID")]
        public virtual Container Container { get; set; }

        [ForeignKey("ShippingLineID")]
        public virtual ShippingLine ShippingLine { get; set; }
        public virtual ICollection<OrderExpense> OrderExpenses { get; set; }
    }
}