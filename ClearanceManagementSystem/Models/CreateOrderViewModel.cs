// CreateOrderViewModel.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace ClearanceManagementSystem.Models
{
    public class CreateOrderViewModel
    {
        [Required]
        [Display(Name = "Client Name")]
        public string ClientName { get; set; }

        [Display(Name = "Phone")]
        public string Phone { get; set; }

        [Display(Name = "Address")]
        public string Address { get; set; }

        [Required]
        [Display(Name = "BL Number")]
        public string BLNumber { get; set; }

        [Required]
        [Display(Name = "Vessel Name")]
        public string VesselName { get; set; }

        [Display(Name = "Voyage Number")]
        public string VoyageNumber { get; set; }

        [Required]
        [Display(Name = "Arrival Date")]
        [DataType(DataType.Date)]
        public DateTime ArrivalDate { get; set; }

        [Required]
        [Display(Name = "Container Number")]
        public string ContainerNumber { get; set; }

        [Display(Name = "Container Type")]
        public string ContainerType { get; set; }

        [Display(Name = "Size")]
        public string Size { get; set; }

        [Required]
        [Display(Name = "Shipping Line Name")]
        public string ShippingLineName { get; set; }
    }
}