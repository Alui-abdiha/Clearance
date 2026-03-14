using ClearanceManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ClearanceManagementSystem {

    [Table("Containers")]
    public class Container
    {
        [Key]
        public int ContainerID { get; set; }
        public int BLID { get; set; }
        public BillOfLading BillOfLading { get; set; }

        public string ContainerNumber { get; set; }
        public string ContainerType { get; set; }
        public string Size { get; set; }

        public int ShippingLineID { get; set; }
        [ForeignKey("ShippingLineID")]
        public ShippingLine ShippingLine { get; set; }
        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.Now;



    }




}
