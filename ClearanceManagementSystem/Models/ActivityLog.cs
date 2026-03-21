using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    [Table("ActivityLogs")]
    public class ActivityLog
    {
        [Key]
        public int ActivityLogID { get; set; }

        [StringLength(128)]
        public string UserId { get; set; }

        [StringLength(256)]
        public string UserEmail { get; set; }

        [Required]
        [StringLength(100)]
        public string ActionType { get; set; }   // Create, Edit, Delete, Login, AssignRole, Payment, etc.

        [Required]
        [StringLength(100)]
        public string Module { get; set; }       // Orders, Clients, Invoice, Receipt, SalaryPayment, Admin

        [StringLength(100)]
        public string RecordId { get; set; }     // e.g. 15, INV-2026-001

        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(50)]
        public string IPAddress { get; set; }

        [StringLength(500)]
        public string Url { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}