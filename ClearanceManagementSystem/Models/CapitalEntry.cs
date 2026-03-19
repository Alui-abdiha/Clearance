using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    [Table("CapitalEntries")]
    public class CapitalEntry
    {
        [Key]
        public int CapitalEntryID { get; set; }

        public DateTime EntryDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(30)]
        public string EntryType { get; set; }   // Initial Capital, Additional Investment, Owner Draw

        [StringLength(150)]
        public string InvestorName { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [StringLength(50)]
        public string PaymentMethod { get; set; }

        [StringLength(100)]
        public string ReferenceNo { get; set; }

        [StringLength(500)]
        public string Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}