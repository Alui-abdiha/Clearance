using ClearanceManagementSystem.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace ClearanceManagementSystem.Controllers
{
    public class AccountingController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index()
        {
            var transactions = db.AccountingTransactions
                .OrderByDescending(x => x.TransactionDate)
                .ToList();

            ViewBag.TotalIncome = transactions
                .Where(x => x.TransactionType == "Income")
                .Sum(x => (decimal?)x.Amount) ?? 0;

            ViewBag.TotalExpense = transactions
                .Where(x => x.TransactionType == "Expense")
                .Sum(x => (decimal?)x.Amount) ?? 0;

            ViewBag.NetBalance = (decimal)ViewBag.TotalIncome - (decimal)ViewBag.TotalExpense;

            return View(transactions);
        }

        public ActionResult IncomeVsExpense()
        {
            var data = db.AccountingTransactions.ToList();

            ViewBag.TotalIncome = data
                .Where(x => x.TransactionType == "Income")
                .Sum(x => (decimal?)x.Amount) ?? 0;

            ViewBag.TotalExpense = data
                .Where(x => x.TransactionType == "Expense")
                .Sum(x => (decimal?)x.Amount) ?? 0;

            ViewBag.NetProfit = (decimal)ViewBag.TotalIncome - (decimal)ViewBag.TotalExpense;

            var monthly = data
                .GroupBy(x => new { x.TransactionDate.Year, x.TransactionDate.Month })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Income = g.Where(x => x.TransactionType == "Income").Sum(x => (decimal?)x.Amount) ?? 0,
                    Expense = g.Where(x => x.TransactionType == "Expense").Sum(x => (decimal?)x.Amount) ?? 0
                })
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month)
                .ToList();

            return View(monthly);
        }
    }
}