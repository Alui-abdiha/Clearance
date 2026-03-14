using ClearanceManagementSystem;
using ClearanceManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ClearanceManagementSystem
{
    [Table("BillsOfLading")]
    public class BillOfLading
    {
        [Key]
        public int BLID { get; set; }
        public string BLNumber { get; set; }

        public int ClientID { get; set; }
        public Client Client { get; set; }
        
        public string VesselName { get; set; }
        public string VoyageNumber { get; set; }
        public DateTime ArrivalDate { get; set; }
        public int FreeDays { get; set; }
        public string PortOfLoading { get; set; }
        public string PortOfDischarge { get; set; }
        public int  CreatedBy { get; set; }
        

    }

}
