using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    [Table("PaymentAccounts")]
    public class PaymentAccount
    {
        [Key]
        public int PaymentAccountID { get; set; }

        [Required]
        [StringLength(100)]
        public string AccountName { get; set; }

        [Required]
        [StringLength(50)]
        public string AccountType { get; set; }

        [StringLength(100)]
        public string AccountNumber { get; set; }

        [StringLength(150)]
        public string HolderName { get; set; }

        [StringLength(100)]
        public string ProviderName { get; set; }

        public decimal CurrentBalance { get; set; }

        [StringLength(20)]
        public string Currency { get; set; } = "USD";

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}