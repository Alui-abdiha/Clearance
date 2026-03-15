//using ClearanceManagementSystem.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web.Mvc;

//namespace ClearanceManagementSystem.Controllers
//{
//    public class DashboardController : Controller
//    {
//        private AppDbContext _context = new AppDbContext();

//        // GET: Dashboard
//        public ActionResult Index()
//        {
//            try
//            {
//                ViewBag.PageTitle = "Dashboard";
//                ViewBag.PageDescription = "Overview of your clearance management system";

//                ViewBag.TotalOrders = _context.Orders.Count();
//                ViewBag.TotalClients = _context.Clients.Count();
//                ViewBag.TotalShippingLines = _context.ShippingLines.Count();

//                return View();
//            }
//            catch (Exception ex)
//            {
//                ViewBag.Error = "Error loading dashboard: " + ex.Message;
//                return View();
//            }
//        }

//        // AJAX endpoint for dashboard data
//        [HttpGet]
//        public ActionResult GetDashboardData()
//        {
//            try
//            {
//                // ========= STATISTICS =========
//                var totalOrders = _context.Orders.Count();
//                var totalClients = _context.Clients.Count();
//                var totalShippingLines = _context.ShippingLines.Count();
//                var totalRevenue = CalculateTotalRevenueFromDatabase();

//                var orderTrend = CalculateOrderTrend();
//                var clientTrend = CalculateClientTrend();
//                var revenueTrend = CalculateRevenueTrend();

//                // ========= RECENT ORDERS =========
//                var recentOrders = _context.Orders
//                    .Include("Client")
//                    .OrderByDescending(o => o.OrderDate)
//                    .Take(10)
//                    .Select(o => new
//                    {
//                        OrderId = o.OrderId,
//                        ClientName = o.Client != null ? o.Client.ClientName : "Unknown",
//                        OrderDate = o.OrderDate.ToString("yyyy-MM-dd HH:mm"),
//                        Status = GetOrderStatus(o),
//                        StatusColor = GetStatusColor(o)
//                    })
//                    .ToList();

//                // ========= ORDER STATUS SUMMARY =========
//                var statusSummary = CalculateOrderStatusSummary(_context.Orders.ToList());

//                // ========= CHART DATA =========
//                var ordersChartData = GetOrdersChartData();

//                // ========= RECENT ACTIVITIES =========
//                var activities = GetRecentActivitiesFromDatabase();

//                return Json(new
//                {
//                    success = true,
//                    stats = new
//                    {
//                        totalOrders,
//                        totalClients,
//                        totalShippingLines,
//                        totalRevenue,
//                        orderTrend,
//                        clientTrend,
//                        revenueTrend
//                    },
//                    recentOrders,
//                    statusSummary,
//                    ordersChartData,
//                    activity = activities
//                }, JsonRequestBehavior.AllowGet);
//            }
//            catch
//            {
//                return Json(new { success = false, message = "Error loading dashboard data" }, JsonRequestBehavior.AllowGet);
//            }
//        }

//        // ========= HELPER METHODS =========

//        private decimal CalculateTotalRevenueFromDatabase()
//        {
//            try
//            {
//                return _context.Orders.Count() * 1500; // replace with real logic later
//            }
//            catch
//            {
//                return 0;
//            }
//        }

//        private int CalculateOrderTrend()
//        {
//            try
//            {
//                var now = DateTime.Now;
//                var currentMonthOrders = _context.Orders.Count(o => o.OrderDate.Month == now.Month && o.OrderDate.Year == now.Year);
//                var lastMonthOrders = _context.Orders.Count(o => o.OrderDate.Month == now.AddMonths(-1).Month && o.OrderDate.Year == now.AddMonths(-1).Year);

//                if (lastMonthOrders == 0) return 100;
//                return (int)(((currentMonthOrders - lastMonthOrders) / (double)lastMonthOrders) * 100);
//            }
//            catch
//            {
//                return 0;
//            }
//        }

//        private int CalculateClientTrend()
//        {
//            try
//            {
//                var currentClients = _context.Clients.Count();
//                var previousClients = currentClients - 3;

//                if (previousClients <= 0) return 100;
//                return (int)(((currentClients - previousClients) / (double)previousClients) * 100);
//            }
//            catch
//            {
//                return 0;
//            }
//        }

//        private int CalculateRevenueTrend()
//        {
//            try
//            {
//                var currentRevenue = CalculateTotalRevenueFromDatabase();
//                var lastRevenue = currentRevenue * 0.8m;

//                if (lastRevenue == 0) return 100;
//                return (int)(((currentRevenue - lastRevenue) / lastRevenue) * 100);
//            }
//            catch
//            {
//                return 0;
//            }
//        }

//        private string GetOrderStatus(Order order)
//        {
//            var days = (DateTime.Now - order.OrderDate).TotalDays;

//            if (days > 10) return "Delayed";
//            if (days > 7) return "Completed";
//            if (days > 3) return "In Progress";
//            if (days > 1) return "Pending";
//            return "New";
//        }

//        private string GetStatusColor(Order order)
//        {
//            switch (GetOrderStatus(order))
//            {
//                case "Completed": return "success";
//                case "In Progress": return "primary";
//                case "Pending": return "warning";
//                case "Delayed": return "danger";
//                default: return "info";
//            }
//        }

//        private object CalculateOrderStatusSummary(List<Order> orders)
//        {
//            int completed = 0, inProgress = 0, pending = 0, delayed = 0, newOrders = 0;

//            foreach (var order in orders)
//            {
//                switch (GetOrderStatus(order))
//                {
//                    case "Completed": completed++; break;
//                    case "In Progress": inProgress++; break;
//                    case "Pending": pending++; break;
//                    case "Delayed": delayed++; break;
//                    default: newOrders++; break;
//                }
//            }

//            return new { completed, inProgress, pending, delayed, newOrders };
//        }

//        private object GetOrdersChartData()
//        {
//            try
//            {
//                var start = DateTime.Today.AddDays(-6);
//                var days = new Dictionary<string, int>
//                {
//                    { "Mon",0 },{ "Tue",0 },{ "Wed",0 },{ "Thu",0 },
//                    { "Fri",0 },{ "Sat",0 },{ "Sun",0 }
//                };

//                var orders = _context.Orders.Where(o => o.OrderDate >= start).ToList();

//                foreach (var o in orders)
//                {
//                    var day = o.OrderDate.ToString("ddd");
//                    if (days.ContainsKey(day)) days[day]++;
//                }

//                return new { labels = days.Keys.ToArray(), data = days.Values.ToArray() };
//            }
//            catch
//            {
//                return new
//                {
//                    labels = new[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" },
//                    data = new[] { 5, 10, 8, 12, 15, 9, 7 }
//                };
//            }
//        }

//        private List<object> GetRecentActivitiesFromDatabase()
//        {
//            var activities = new List<object>();

//            var orders = _context.Orders.Include("Client")
//                .OrderByDescending(o => o.OrderDate)
//                .Take(5)
//                .ToList();

//            foreach (var o in orders)
//            {
//                activities.Add(new
//                {
//                    icon = "file-invoice",
//                    color = "success",
//                    description = $"Order #{o.OrderId} created for {o.Client?.ClientName ?? "Client"}",
//                    timeAgo = GetTimeAgo(o.OrderDate)
//                });
//            }

//            return activities;
//        }

//        private string GetTimeAgo(DateTime date)
//        {
//            var span = DateTime.Now - date;

//            if (span.TotalMinutes < 1) return "Just now";
//            if (span.TotalHours < 1) return $"{(int)span.TotalMinutes} minutes ago";
//            if (span.TotalDays < 1) return $"{(int)span.TotalHours} hours ago";
//            return $"{(int)span.TotalDays} days ago";
//        }

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing) _context.Dispose();
//            base.Dispose(disposing);
//        }
//    }
//}
