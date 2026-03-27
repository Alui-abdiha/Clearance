using ClearanceManagementSystem.Models;
using System.Collections.Generic;

namespace ClearanceManagementSystem.ViewModels
{
    public class ClientStatementViewModel
    {
        public int ClientID { get; set; }
        public string ClientName { get; set; }

        public List<Invoice> Invoices { get; set; }
        public List<Receipt> Receipts { get; set; }

        public decimal TotalInvoiced { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal Balance { get; set; }
    }
}