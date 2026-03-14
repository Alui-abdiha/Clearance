//using System;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;

//namespace ClearanceManagementSystem.Models
//{
//    public class ReportFilter
//    {
//        [Display(Name = "Report Type")]
//        [Required(ErrorMessage = "Please select a report type")]
//        public string ReportType { get; set; }

//        [Display(Name = "Start Date")]
//        [DataType(DataType.Date)]
//        [Required(ErrorMessage = "Start date is required")]
//        public DateTime StartDate { get; set; } = DateTime.Today.AddDays(-30);

//        [Display(Name = "End Date")]
//        [DataType(DataType.Date)]
//        [Required(ErrorMessage = "End date is required")]
//        public DateTime EndDate { get; set; } = DateTime.Today;

//        [Display(Name = "Client")]
//        public int? ClientId { get; set; }

//        [Display(Name = "Shipping Line")]
//        public int? ShippingLineId { get; set; }

//        [Display(Name = "Status")]
//        public string Status { get; set; }

//        [Display(Name = "Container Type")]
//        public string ContainerType { get; set; }
//    }

//    public class ReportResult
//    {
//        public string ReportTitle { get; set; }
//        public DateTime GeneratedDate { get; set; }
//        public string FilterSummary { get; set; }
//        public object Data { get; set; }
//        public ReportSummary Summary { get; set; }
//    }

//    public class ReportSummary
//    {
//        public int TotalOrders { get; set; }
//        public int TotalClients { get; set; }
//        public int TotalContainers { get; set; }
//        public decimal TotalRevenue { get; set; }
//        public decimal AverageProcessingTime { get; set; }
//        public int PendingOrders { get; set; }
//        public int CompletedOrders { get; set; }
//    }

//    public class OrderReport
//    {
//        public int OrderId { get; set; }
//        public string ClientName { get; set; }
//        public string ContainerNumber { get; set; }
//        public string ShippingLine { get; set; }
//        public DateTime OrderDate { get; set; }
//        public DateTime? CompletionDate { get; set; }
//        public string Status { get; set; }
//        public decimal Amount { get; set; }
//        public int ProcessingDays { get; set; }

//        // Helper property for UI
//        public string StatusClass
//        {
//            get
//            {
//                return Status?.ToLower() switch
//                {
//                    "new" => "badge-new",
//                    "pending" => "badge-pending",
//                    "in progress" => "badge-progress",
//                    "completed" => "badge-completed",
//                    "delayed" => "badge-delayed",
//                    _ => "badge-secondary"
//                };
//            }
//        }

//        public string OrderDateFormatted => OrderDate.ToString("MMM dd, yyyy");
//        public string AmountFormatted => $"${Amount:N2}";
//    }

//    public class FinancialReport
//    {
//        public string Period { get; set; }
//        public int OrderCount { get; set; }
//        public decimal TotalRevenue { get; set; }
//        public decimal AverageRevenue { get; set; }
//        public decimal PendingPayments { get; set; }
//        public decimal ReceivedPayments { get; set; }

//        public string TotalRevenueFormatted => $"${TotalRevenue:N2}";
//        public string AverageRevenueFormatted => $"${AverageRevenue:N2}";
//        public string PendingPaymentsFormatted => $"${PendingPayments:N2}";
//        public string ReceivedPaymentsFormatted => $"${ReceivedPayments:N2}";
//    }

//    public class ClientReport
//    {
//        public string ClientName { get; set; }
//        public int TotalOrders { get; set; }
//        public decimal TotalSpent { get; set; }
//        public DateTime LastOrderDate { get; set; }
//        public decimal AverageOrderValue { get; set; }
//        public string Status { get; set; }

//        public string TotalSpentFormatted => $"${TotalSpent:N2}";
//        public string AverageOrderValueFormatted => $"${AverageOrderValue:N2}";
//        public string LastOrderDateFormatted => LastOrderDate.ToString("MMM dd, yyyy");
//        public string StatusClass => Status == "Active" ? "badge-success" : "badge-secondary";
//    }

//    public class ContainerReport
//    {
//        public string ContainerNumber { get; set; }
//        public string ContainerType { get; set; }
//        public string Size { get; set; }
//        public string ShippingLine { get; set; }
//        public string Status { get; set; }
//        public DateTime ArrivalDate { get; set; }
//        public DateTime? ClearanceDate { get; set; }
//        public int DaysInPort { get; set; }
//        public decimal Demurrage { get; set; }

//        public string StatusClass
//        {
//            get
//            {
//                return Status?.ToLower() switch
//                {
//                    "cleared" => "badge-success",
//                    "in port" => "badge-primary",
//                    "pending clearance" => "badge-warning",
//                    "demurrage" => "badge-danger",
//                    "damaged" => "badge-dark",
//                    _ => "badge-info"
//                };
//            }
//        }

//        public string ArrivalDateFormatted => ArrivalDate.ToString("MMM dd, yyyy");
//        public string ClearanceDateFormatted => ClearanceDate?.ToString("MMM dd, yyyy") ?? "Not Cleared";
//        public string DemurrageFormatted => $"${Demurrage:N2}";
//        public bool IsOverdue => DaysInPort > 7;
//    }

//    // For quick stats display
//    public class QuickStats
//    {
//        public int TodayOrders { get; set; }
//        public int WeeklyOrders { get; set; }
//        public int MonthlyOrders { get; set; }
//        public int PendingOrders { get; set; }
//        public decimal TodayRevenue { get; set; }
//        public decimal MonthlyRevenue { get; set; }
//        public int ActiveContainers { get; set; }
//        public int OverdueContainers { get; set; }

//        public string TodayRevenueFormatted => $"${TodayRevenue:N2}";
//        public string MonthlyRevenueFormatted => $"${MonthlyRevenue:N2}";
//    }
//}