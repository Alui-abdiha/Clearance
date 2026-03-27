namespace ClearanceManagementSystem.ViewModels
{
    public class MonthlyRevenueViewModel
    {
        public int Month { get; set; }
        public string MonthName { get; set; }
        public decimal TotalInvoiced { get; set; }
        public decimal TotalReceived { get; set; }
        public decimal Outstanding { get; set; }
    }
}