using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ClearanceManagementSystem.Models
{
    public class DashboardViewMModel
    {
        // Key Metrics
        [Key]
        public int Id { get; set; }
        public int TotalOrders { get; set; }
        public int TotalClients { get; set; }
        public int TotalContainers { get; set; }
        public int ActiveAccounts { get; set; }
        public decimal TotalRevenue { get; set; }
        public int PendingOrders { get; set; }

        // Quick Stats
        public int TodayOrders { get; set; }
        public decimal TodayRevenue { get; set; }
        public double WeeklyGrowth { get; set; }

        // Recent Activity
        public List<Order> RecentOrders { get; set; }
        public List<Client> RecentClients { get; set; }
        // Top Performers
        public List<Client> TopClients { get; set; }

        public DashboardViewMModel()
        {
            RecentOrders = new List<Order>();
            RecentClients = new List<Client>();
            TopClients = new List<Client>();
        }
    }
}
