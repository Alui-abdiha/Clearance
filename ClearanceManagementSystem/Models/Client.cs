using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    [Table("Clients")]
    public class Client
    {
        [Key]
        public int ClientID { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Client Name")]
        public string ClientName { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Contact Person")]
        public string ContactPerson { get; set; }

        [Required]
        [StringLength(20)]
        [Phone(ErrorMessage = "Invalid phone number")]
        public string Phone { get; set; }

        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Required]
        [StringLength(255)]
        public string Address { get; set; }

        [StringLength(50)]
        public string Company { get; set; }

        [StringLength(20)]
        public string TaxID { get; set; }

        [Display(Name = "Credit Limit")]
        [Column(TypeName = "money")]
        public decimal CreditLimit { get; set; }

        [Display(Name = "Current Balance")]
        [Column(TypeName = "money")]
        public decimal CurrentBalance { get; set; }

        [Display(Name = "Registration Date")]
        [DataType(DataType.Date)]
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        [StringLength(500)]
        public string Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<Order> Orders { get; set; } = new HashSet<Order>();
    }
}