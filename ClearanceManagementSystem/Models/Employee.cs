using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    [Table("Employees")]
    public class Employee
    {
        [Key]
        public int EmployeeID { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        [StringLength(20)]
        public string Phone { get; set; }

        [Required]
        [StringLength(255)]
        public string Address { get; set; }

        [Required]
        [StringLength(50)]
        public string Role { get; set; } // Manager, Accountant, Operator, etc.

        [Required]
        [Range(0, double.MaxValue)]
        [Display(Name = "Monthly Salary")]
        public decimal MonthlySalary { get; set; }

        [Display(Name = "Current Balance")]
        public decimal CurrentBalance { get; set; } // Can be positive (owed) or negative (advanced)

        [Display(Name = "Hire Date")]
        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        [StringLength(500)]
        public string Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property for salary payments
        public virtual ICollection<SalaryPayment> SalaryPayments { get; set; }
    }

    [Table("SalaryPayments")]
    public class SalaryPayment
    {
        [Key]
        public int SalaryPaymentID { get; set; }

        [Required]
        public int EmployeeID { get; set; }

        [ForeignKey("EmployeeID")]
        public virtual Employee Employee { get; set; }

        [Required]
        [Display(Name = "Payment Date")]
        [DataType(DataType.Date)]
        public DateTime PaymentDate { get; set; }

        [Required]
        [Display(Name = "For Month")]
        public int ForMonth { get; set; } // 1-12

        [Required]
        [Display(Name = "For Year")]
        public int ForYear { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        [Display(Name = "Amount Paid")]
        public decimal AmountPaid { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Payment Type")]
        public string PaymentType { get; set; } // Regular, Advance, Bonus, Deduction

        [StringLength(50)]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; } // Cash, Zaad, Bank Transfer

        [StringLength(100)]
        [Display(Name = "Reference No")]
        public string ReferenceNumber { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Display(Name = "Is Advance Payment?")]
        public bool IsAdvancePayment { get; set; }

        [Display(Name = "Is Early Payment?")]
        public bool IsEarlyPayment { get; set; }

        [Display(Name = "Regular Payment Date")]
        [DataType(DataType.Date)]
        public DateTime? RegularPaymentDate { get; set; } // When the salary should normally be paid (e.g., 1st of next month)

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Calculated properties
        [NotMapped]
        public string PaymentPeriod => $"{new DateTime(ForYear, ForMonth, 1):MMMM yyyy}";

        [NotMapped]
        public string PaymentStatus
        {
            get
            {
                if (IsAdvancePayment) return "Advance";
                if (IsEarlyPayment) return "Early";
                return "Regular";
            }
        }
    }
}