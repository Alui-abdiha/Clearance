using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    public class CommunicationLog
    {
        [Key]
        public int CommunicationLogID { get; set; }

        public int? ClientID { get; set; }
        public int? OrderId { get; set; }
        public int? InvoiceID { get; set; }
        public int? ReceiptID { get; set; }
        public int? QuotationID { get; set; }
        public int? EmployeeID { get; set; }

        [Required]
        [StringLength(20)]
        public string Channel { get; set; }

        [Required]
        [StringLength(200)]
        public string Recipient { get; set; }

        [StringLength(250)]
        public string Subject { get; set; }

        [Required]
        public string MessageBody { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        public DateTime? SentAt { get; set; }

        [StringLength(1000)]
        public string ErrorMessage { get; set; }

        [StringLength(128)]
        public string CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}