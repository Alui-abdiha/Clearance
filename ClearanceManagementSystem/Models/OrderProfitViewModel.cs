namespace ClearanceManagementSystem.Models
{
    public class OrderProfitViewModel
    {
        public int OrderId { get; set; }
        public string ClientName { get; set; }
        public string ContainerNumber { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal Profit => TotalIncome - TotalExpense;
    }
}