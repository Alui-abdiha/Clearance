using ClearanceManagementSystem.Models;
using System;
using System.Collections.Generic;

namespace ClearanceManagementSystem.ViewModels
{
    public class GeneralFinancialSummaryViewModel
    {
        public string CompanyName { get; set; }
        public string CompanyAddress { get; set; }
        public string CompanyPhone { get; set; }
        public string CompanyEmail { get; set; }
        public string LogoPath { get; set; }

        public string ReportTitle { get; set; }
        public string FromDateText { get; set; }
        public string ToDateText { get; set; }
        public DateTime PrintedDate { get; set; }
        public string PreparedBy { get; set; }

        public int TotalInvoices { get; set; }
        public decimal TotalInvoicedAmount { get; set; }

        public int TotalReceipts { get; set; }
        public decimal TotalCollectedAmount { get; set; }

        public decimal OutstandingBalance { get; set; }
        public int TotalClients { get; set; }

        public int PaidInvoices { get; set; }
        public int PendingInvoices { get; set; }
        public int PartialInvoices { get; set; }

        public List<PaymentMethodReportViewModel> PaymentMethods { get; set; }
        public List<Invoice> RecentInvoices { get; set; }
        public List<Receipt> RecentReceipts { get; set; }

        public GeneralFinancialSummaryViewModel()
        {
            PaymentMethods = new List<PaymentMethodReportViewModel>();
            RecentInvoices = new List<Invoice>();
            RecentReceipts = new List<Receipt>();
        }
    }
}