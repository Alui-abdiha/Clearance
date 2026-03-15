using ClearanceManagementSystem.Models;
using System;
using System.Collections.Generic;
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
                ViewBag.TotalRevenue = CalculateTotalRevenueFromDatabase();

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
                var totalRevenue = CalculateTotalRevenueFromDatabase();

                var orderTrend = CalculateOrderTrend();
                var clientTrend = CalculateClientTrend();
                var revenueTrend = CalculateRevenueTrend();

                var recentOrders = _context.Orders
                    .Include("Client")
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
                var activities = GetRecentActivitiesFromDatabase();

                return Json(new
                {
                    success = true,
                    stats = new
                    {
                        totalOrders,
                        totalClients,
                        totalShippingLines,
                        totalRevenue,
                        orderTrend,
                        clientTrend,
                        revenueTrend
                    },
                    recentOrders,
                    statusSummary,
                    ordersChartData,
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

        private decimal CalculateTotalRevenueFromDatabase()
        {
            try
            {
                return _context.Invoices.Any()
                    ? (_context.Invoices.Sum(i => (decimal?)i.TotalAmount) ?? 0)
                    : 0;
            }
            catch
            {
                return 0;
            }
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

        private int CalculateRevenueTrend()
        {
            try
            {
                var now = DateTime.Now;
                var lastMonth = now.AddMonths(-1);

                var currentMonthRevenue = _context.Invoices
                    .Where(i => i.InvoiceDate.Month == now.Month && i.InvoiceDate.Year == now.Year)
                    .Sum(i => (decimal?)i.TotalAmount) ?? 0;

                var lastMonthRevenue = _context.Invoices
                    .Where(i => i.InvoiceDate.Month == lastMonth.Month && i.InvoiceDate.Year == lastMonth.Year)
                    .Sum(i => (decimal?)i.TotalAmount) ?? 0;

                if (lastMonthRevenue == 0)
                    return currentMonthRevenue > 0 ? 100 : 0;

                return (int)(((currentMonthRevenue - lastMonthRevenue) / lastMonthRevenue) * 100);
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
                    .Where(o => o.OrderDate >= startDate)
                    .ToList();

                var labels = last7Days
                    .Select(d => d.ToString("ddd"))
                    .ToArray();

                var data = last7Days
                    .Select(d => orders.Count(o => o.OrderDate.Date == d.Date))
                    .ToArray();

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

        private List<object> GetRecentActivitiesFromDatabase()
        {
            var activities = new List<object>();

            try
            {
                var recentOrders = _context.Orders
                    .Include("Client")
                    .OrderByDescending(o => o.OrderDate)
                    .Take(5)
                    .ToList();

                foreach (var order in recentOrders)
                {
                    activities.Add(new
                    {
                        icon = "file-invoice",
                        color = "success",
                        description = $"Order #{order.OrderId} created for {order.Client?.ClientName ?? "Client"}",
                        timeAgo = GetTimeAgo(order.OrderDate)
                    });
                }

                var recentInvoices = _context.Invoices
                    .Include("Client")
                    .OrderByDescending(i => i.CreatedAt)
                    .Take(5)
                    .ToList();

                foreach (var invoice in recentInvoices)
                {
                    activities.Add(new
                    {
                        icon = "file-invoice-dollar",
                        color = "primary",
                        description = $"Invoice {invoice.InvoiceNo} created for {invoice.Client?.ClientName ?? "Client"}",
                        timeAgo = GetTimeAgo(invoice.CreatedAt)
                    });
                }

                return activities
                    .OrderBy(a => ExtractMinutesAgo(a))
                    .Take(8)
                    .Cast<object>()
                    .ToList();
            }
            catch
            {
                return activities;
            }
        }

        private int ExtractMinutesAgo(object activity)
        {
            return 0;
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
    }
}