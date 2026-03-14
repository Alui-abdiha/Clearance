using System;
using System.ComponentModel.DataAnnotations;

namespace ClearanceManagementSystem.Models
{
    public class EmployeeViewModel
    {
        public int EmployeeID { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Role is required")]
        public string Role { get; set; }

        [Required(ErrorMessage = "Monthly salary is required")]
        [Range(1, 100000, ErrorMessage = "Salary must be between $1 and $100,000")]
        [Display(Name = "Monthly Salary")]
        public decimal MonthlySalary { get; set; }

        [Display(Name = "Hire Date")]
        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; } = DateTime.Now;

        [Display(Name = "Notes")]
        public string Notes { get; set; }
    }

    public class SalaryPaymentViewModel
    {
        public int SalaryPaymentID { get; set; }

        [Required(ErrorMessage = "Employee is required")]
        [Display(Name = "Employee")]
        public int EmployeeID { get; set; }

        [Required(ErrorMessage = "Payment date is required")]
        [Display(Name = "Payment Date")]
        [DataType(DataType.Date)]
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Month is required")]
        [Range(1, 12, ErrorMessage = "Month must be between 1 and 12")]
        [Display(Name = "For Month")]
        public int ForMonth { get; set; } = DateTime.Now.Month;

        [Required(ErrorMessage = "Year is required")]
        [Range(2020, 2030, ErrorMessage = "Year must be between 2020 and 2030")]
        [Display(Name = "For Year")]
        public int ForYear { get; set; } = DateTime.Now.Year;

        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, 100000, ErrorMessage = "Amount must be greater than 0")]
        [Display(Name = "Amount Paid")]
        public decimal AmountPaid { get; set; }

        [Required(ErrorMessage = "Payment type is required")]
        [Display(Name = "Payment Type")]
        public string PaymentType { get; set; } = "Regular";

        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; } = "Cash";

        [Display(Name = "Reference Number")]
        public string ReferenceNumber { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "This is an advance payment")]
        public bool IsAdvancePayment { get; set; }

        [Display(Name = "This is an early payment")]
        public bool IsEarlyPayment { get; set; }

        [Display(Name = "Regular Payment Date")]
        [DataType(DataType.Date)]
        public DateTime? RegularPaymentDate { get; set; }

        // Display properties
        [Display(Name = "Employee Name")]
        public string EmployeeName { get; set; }

        [Display(Name = "Monthly Salary")]
        public decimal MonthlySalary { get; set; }

        [Display(Name = "Current Balance")]
        public decimal CurrentBalance { get; set; }

        [Display(Name = "Payment Period")]
        public string PaymentPeriod => $"{new DateTime(ForYear, ForMonth, 1):MMMM yyyy}";
    }
}