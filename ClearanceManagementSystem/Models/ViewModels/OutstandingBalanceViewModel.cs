using System;

namespace ClearanceManagementSystem.ViewModels
{
    public class OutstandingBalanceViewModel
    {
        public int InvoiceID { get; set; }
        public string InvoiceNo { get; set; }
        public string ClientName { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal Balance { get; set; }
        public string Status { get; set; }
    }
}