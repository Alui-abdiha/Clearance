using ClearanceManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace ClearanceManagementSystem.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context = new AppDbContext();

        // GET: Dashboard
        public ActionResult Index()
        {
            try
            {
                ViewBag.TotalOrders = _context.Orders.Count();
                ViewBag.TotalClients = _context.Clients.Count();
                ViewBag.TotalShippingLines = _context.ShippingLines.Count();

                ViewBag.TotalIncome = CalculateTotalIncome();
                ViewBag.TotalExpense = CalculateTotalExpense();
                ViewBag.NetProfit = CalculateNetProfit();

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error loading dashboard: " + ex.Message;
                return View();
            }
        }

        [HttpGet]
        public ActionResult GetDashboardData()
        {
            try
            {
                var totalOrders = _context.Orders.Count();
                var totalClients = _context.Clients.Count();
                var totalShippingLines = _context.ShippingLines.Count();

                var totalIncome = CalculateTotalIncome();
                var totalExpense = CalculateTotalExpense();
                var netProfit = totalIncome - totalExpense;

                var orderTrend = CalculateOrderTrend();
                var clientTrend = CalculateClientTrend();
                var incomeTrend = CalculateIncomeTrend();
                var expenseTrend = CalculateExpenseTrend();

                var recentOrders = _context.Orders
                    .Include(o => o.Client)
                    .OrderByDescending(o => o.OrderDate)
                    .Take(10)
                    .ToList()
                    .Select(o => new
                    {
                        OrderId = o.OrderId,
                        ClientName = o.Client != null ? o.Client.ClientName : "Unknown",
                        OrderDate = o.OrderDate.ToString("yyyy-MM-dd HH:mm"),
                        Status = GetOrderStatus(o),
                        StatusColor = GetStatusColor(o)
                    })
                    .ToList();

                var allOrders = _context.Orders.ToList();
                var statusSummary = CalculateOrderStatusSummary(allOrders);
                var ordersChartData = GetOrdersChartData();
                var incomeExpenseChartData = GetIncomeExpenseChartData();
                var profitPerOrder = GetProfitPerOrder();
                var monthlyExpenseSummary = GetMonthlyExpenseSummary();
                var activities = GetRecentActivitiesFromDatabase();

                return Json(new
                {
                    success = true,
                    stats = new
                    {
                        totalOrders,
                        totalClients,
                        totalShippingLines,
                        totalIncome,
                        totalExpense,
                        netProfit,
                        orderTrend,
                        clientTrend,
                        incomeTrend,
                        expenseTrend
                    },
                    recentOrders,
                    statusSummary,
                    ordersChartData,
                    incomeExpenseChartData,
                    profitPerOrder,
                    monthlyExpenseSummary,
                    activity = activities
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Error loading dashboard data",
                    error = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        private decimal CalculateTotalIncome()
        {
            try
            {
                return _context.AccountingTransactions
                    .Where(t => t.TransactionType == "Income")
                    .Sum(t => (decimal?)t.Amount) ?? 0;
            }
            catch
            {
                return 0;
            }
        }

        private decimal CalculateTotalExpense()
        {
            try
            {
                return _context.AccountingTransactions
                    .Where(t => t.TransactionType == "Expense")
                    .Sum(t => (decimal?)t.Amount) ?? 0;
            }
            catch
            {
                return 0;
            }
        }

        private decimal CalculateNetProfit()
        {
            return CalculateTotalIncome() - CalculateTotalExpense();
        }

        private int CalculateOrderTrend()
        {
            try
            {
                var now = DateTime.Now;
                var lastMonth = now.AddMonths(-1);

                var currentMonthOrders = _context.Orders.Count(o =>
                    o.OrderDate.Month == now.Month &&
                    o.OrderDate.Year == now.Year);

                var lastMonthOrders = _context.Orders.Count(o =>
                    o.OrderDate.Month == lastMonth.Month &&
                    o.OrderDate.Year == lastMonth.Year);

                if (lastMonthOrders == 0)
                    return currentMonthOrders > 0 ? 100 : 0;

                return (int)(((currentMonthOrders - lastMonthOrders) / (double)lastMonthOrders) * 100);
            }
            catch
            {
                return 0;
            }
        }

        private int CalculateClientTrend()
        {
            try
            {
                var now = DateTime.Now;
                var lastMonth = now.AddMonths(-1);

                var currentMonthClients = _context.Clients.Count(c =>
                    c.CreatedAt.Month == now.Month &&
                    c.CreatedAt.Year == now.Year);

                var lastMonthClients = _context.Clients.Count(c =>
                    c.CreatedAt.Month == lastMonth.Month &&
                    c.CreatedAt.Year == lastMonth.Year);

                if (lastMonthClients == 0)
                    return currentMonthClients > 0 ? 100 : 0;

                return (int)(((currentMonthClients - lastMonthClients) / (double)lastMonthClients) * 100);
            }
            catch
            {
                return 0;
            }
        }

        private int CalculateIncomeTrend()
        {
            try
            {
                var now = DateTime.Now;
                var lastMonth = now.AddMonths(-1);

                var currentMonthIncome = _context.AccountingTransactions
                    .Where(t => t.TransactionType == "Income"
                             && t.TransactionDate.Month == now.Month
                             && t.TransactionDate.Year == now.Year)
                    .Sum(t => (decimal?)t.Amount) ?? 0;

                var lastMonthIncome = _context.AccountingTransactions
                    .Where(t => t.TransactionType == "Income"
                             && t.TransactionDate.Month == lastMonth.Month
                             && t.TransactionDate.Year == lastMonth.Year)
                    .Sum(t => (decimal?)t.Amount) ?? 0;

                if (lastMonthIncome == 0)
                    return currentMonthIncome > 0 ? 100 : 0;

                return (int)(((currentMonthIncome - lastMonthIncome) / lastMonthIncome) * 100);
            }
            catch
            {
                return 0;
            }
        }

        private int CalculateExpenseTrend()
        {
            try
            {
                var now = DateTime.Now;
                var lastMonth = now.AddMonths(-1);

                var currentMonthExpense = _context.AccountingTransactions
                    .Where(t => t.TransactionType == "Expense"
                             && t.TransactionDate.Month == now.Month
                             && t.TransactionDate.Year == now.Year)
                    .Sum(t => (decimal?)t.Amount) ?? 0;

                var lastMonthExpense = _context.AccountingTransactions
                    .Where(t => t.TransactionType == "Expense"
                             && t.TransactionDate.Month == lastMonth.Month
                             && t.TransactionDate.Year == lastMonth.Year)
                    .Sum(t => (decimal?)t.Amount) ?? 0;

                if (lastMonthExpense == 0)
                    return currentMonthExpense > 0 ? 100 : 0;

                return (int)(((currentMonthExpense - lastMonthExpense) / lastMonthExpense) * 100);
            }
            catch
            {
                return 0;
            }
        }

        private string GetOrderStatus(Order order)
        {
            var days = (DateTime.Now - order.OrderDate).TotalDays;

            if (days > 10) return "Delayed";
            if (days > 7) return "Completed";
            if (days > 3) return "In Progress";
            if (days > 1) return "Pending";
            return "New";
        }

        private string GetStatusColor(Order order)
        {
            switch (GetOrderStatus(order))
            {
                case "Completed": return "success";
                case "In Progress": return "primary";
                case "Pending": return "warning";
                case "Delayed": return "danger";
                default: return "info";
            }
        }

        private object CalculateOrderStatusSummary(List<Order> orders)
        {
            int completed = 0, inProgress = 0, pending = 0, delayed = 0, newOrders = 0;

            foreach (var order in orders)
            {
                switch (GetOrderStatus(order))
                {
                    case "Completed":
                        completed++;
                        break;
                    case "In Progress":
                        inProgress++;
                        break;
                    case "Pending":
                        pending++;
                        break;
                    case "Delayed":
                        delayed++;
                        break;
                    default:
                        newOrders++;
                        break;
                }
            }

            return new
            {
                completed,
                inProgress,
                pending,
                delayed,
                newOrders
            };
        }

        private object GetOrdersChartData()
        {
            try
            {
                var startDate = DateTime.Today.AddDays(-6);

                var last7Days = Enumerable.Range(0, 7)
                    .Select(i => DateTime.Today.AddDays(i - 6))
                    .ToList();

                var orders = _context.Orders
                    .Where(o => DbFunctions.TruncateTime(o.OrderDate) >= DbFunctions.TruncateTime(startDate))
                    .ToList();

                var labels = last7Days.Select(d => d.ToString("ddd")).ToArray();
                var data = last7Days.Select(d => orders.Count(o => o.OrderDate.Date == d.Date)).ToArray();

                return new
                {
                    labels,
                    data
                };
            }
            catch
            {
                return new
                {
                    labels = new[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" },
                    data = new[] { 0, 0, 0, 0, 0, 0, 0 }
                };
            }
        }

        private object GetIncomeExpenseChartData()
        {
            try
            {
                var last6Months = Enumerable.Range(0, 6)
                    .Select(i => DateTime.Now.AddMonths(-5 + i))
                    .ToList();

                var labels = last6Months
                    .Select(d => d.ToString("MMM"))
                    .ToArray();

                var incomeData = last6Months
                    .Select(m => _context.AccountingTransactions
                        .Where(t => t.TransactionType == "Income"
                                 && t.TransactionDate.Month == m.Month
                                 && t.TransactionDate.Year == m.Year)
                        .Sum(t => (decimal?)t.Amount) ?? 0)
                    .ToArray();

                var expenseData = last6Months
                    .Select(m => _context.AccountingTransactions
                        .Where(t => t.TransactionType == "Expense"
                                 && t.TransactionDate.Month == m.Month
                                 && t.TransactionDate.Year == m.Year)
                        .Sum(t => (decimal?)t.Amount) ?? 0)
                    .ToArray();

                return new
                {
                    labels,
                    incomeData,
                    expenseData
                };
            }
            catch
            {
                return new
                {
                    labels = new[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun" },
                    incomeData = new decimal[] { 0, 0, 0, 0, 0, 0 },
                    expenseData = new decimal[] { 0, 0, 0, 0, 0, 0 }
                };
            }
        }

        private object GetProfitPerOrder()
        {
            try
            {
                var orders = _context.Orders
                    .Include(o => o.Client)
                    .ToList();

                var result = orders.Select(o =>
                {
                    var expense = _context.OrderExpenses
                        .Where(e => e.OrderId == o.OrderId)
                        .Sum(e => (decimal?)e.Amount) ?? 0;

                    var income = _context.AccountingTransactions
                        .Where(t => t.TransactionType == "Income" && t.OrderId == o.OrderId)
                        .Sum(t => (decimal?)t.Amount) ?? 0;

                    return new
                    {
                        orderId = o.OrderId,
                        clientName = o.Client != null ? o.Client.ClientName : "Unknown",
                        income,
                        expense,
                        profit = income - expense
                    };
                })
                .OrderByDescending(x => x.profit)
                .Take(10)
                .ToList();

                return result;
            }
            catch
            {
                return new List<object>();
            }
        }

        private object GetMonthlyExpenseSummary()
        {
            try
            {
                var data = _context.OrderExpenses
                    .GroupBy(e => new { e.ExpenseDate.Year, e.ExpenseDate.Month })
                    .Select(g => new
                    {
                        year = g.Key.Year,
                        month = g.Key.Month,
                        total = g.Sum(x => x.Amount)
                    })
                    .OrderByDescending(x => x.year)
                    .ThenByDescending(x => x.month)
                    .Take(6)
                    .ToList();

                return data;
            }
            catch
            {
                return new List<object>();
            }
        }

        private List<object> GetRecentActivitiesFromDatabase()
        {
            var activities = new List<ActivityItem>();

            try
            {
                var recentOrders = _context.Orders
                    .Include(o => o.Client)
                    .OrderByDescending(o => o.OrderDate)
                    .Take(5)
                    .ToList();

                foreach (var order in recentOrders)
                {
                    activities.Add(new ActivityItem
                    {
                        Icon = "file-invoice",
                        Color = "success",
                        Description = $"Order #{order.OrderId} created for {order.Client?.ClientName ?? "Client"}",
                        TimeAgo = GetTimeAgo(order.OrderDate),
                        SortDate = order.OrderDate
                    });
                }

                var recentInvoices = _context.Invoices
                    .Include(i => i.Client)
                    .OrderByDescending(i => i.CreatedAt)
                    .Take(5)
                    .ToList();

                foreach (var invoice in recentInvoices)
                {
                    activities.Add(new ActivityItem
                    {
                        Icon = "file-invoice-dollar",
                        Color = "primary",
                        Description = $"Invoice {invoice.InvoiceNo} created for {invoice.Client?.ClientName ?? "Client"}",
                        TimeAgo = GetTimeAgo(invoice.CreatedAt),
                        SortDate = invoice.CreatedAt
                    });
                }

                var recentReceipts = _context.Receipts
                    .Include(r => r.Invoice)
                    .OrderByDescending(r => r.CreatedAt)
                    .Take(5)
                    .ToList();

                foreach (var receipt in recentReceipts)
                {
                    activities.Add(new ActivityItem
                    {
                        Icon = "money-bill-wave",
                        Color = "info",
                        Description = $"Receipt #{receipt.ReceiptID} received payment of ${receipt.AmountPaid:N2}",
                        TimeAgo = GetTimeAgo(receipt.CreatedAt),
                        SortDate = receipt.CreatedAt
                    });
                }

                var recentExpenses = _context.OrderExpenses
                    .OrderByDescending(e => e.CreatedAt)
                    .Take(5)
                    .ToList();

                foreach (var expense in recentExpenses)
                {
                    activities.Add(new ActivityItem
                    {
                        Icon = "wallet",
                        Color = "danger",
                        Description = $"Expense '{expense.Title}' added: ${expense.Amount:N2}",
                        TimeAgo = GetTimeAgo(expense.CreatedAt),
                        SortDate = expense.CreatedAt
                    });
                }

                return activities
                    .OrderByDescending(a => a.SortDate)
                    .Take(10)
                    .Select(a => new
                    {
                        icon = a.Icon,
                        color = a.Color,
                        description = a.Description,
                        timeAgo = a.TimeAgo
                    })
                    .Cast<object>()
                    .ToList();
            }
            catch
            {
                return new List<object>();
            }
        }

        private string GetTimeAgo(DateTime date)
        {
            var span = DateTime.Now - date;

            if (span.TotalMinutes < 1)
                return "Just now";

            if (span.TotalHours < 1)
                return $"{(int)span.TotalMinutes} minutes ago";

            if (span.TotalDays < 1)
                return $"{(int)span.TotalHours} hours ago";

            return $"{(int)span.TotalDays} days ago";
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _context.Dispose();

            base.Dispose(disposing);
        }

        private class ActivityItem
        {
            public string Icon { get; set; }
            public string Color { get; set; }
            public string Description { get; set; }
            public string TimeAgo { get; set; }
            public DateTime SortDate { get; set; }
        }
    }
}