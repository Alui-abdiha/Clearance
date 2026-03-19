using ClearanceManagementSystem.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace ClearanceManagementSystem.Controllers
{
    public class OrderExpensesController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index(int? orderId)
        {
            var expenses = db.OrderExpenses
                .Include(x => x.Order)
                .AsQueryable();

            if (orderId.HasValue)
            {
                expenses = expenses.Where(x => x.OrderId == orderId.Value);
                ViewBag.OrderId = orderId.Value;
            }

            ViewBag.TotalExpense = expenses.Any() ? expenses.Sum(x => x.Amount) : 0;
            return View(expenses.OrderByDescending(x => x.ExpenseDate).ToList());
        }

        public ActionResult Create(int? orderId)
        {
            ViewBag.OrderId = new SelectList(db.Orders.ToList(), "OrderId", "OrderId", orderId);

            var model = new OrderExpense
            {
                ExpenseDate = DateTime.Now
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(OrderExpense expense)
        {
            if (ModelState.IsValid)
            {
                expense.CreatedAt = DateTime.Now;
                db.OrderExpenses.Add(expense);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Expense added successfully!";
                return RedirectToAction("Index", new { orderId = expense.OrderId });
            }

            ViewBag.OrderId = new SelectList(db.Orders.ToList(), "OrderId", "OrderId", expense.OrderId);
            return View(expense);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var expense = db.OrderExpenses.Find(id);
            if (expense == null) return HttpNotFound();

            ViewBag.OrderId = new SelectList(db.Orders.ToList(), "OrderId", "OrderId", expense.OrderId);
            return View(expense);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(OrderExpense expense)
        {
            if (ModelState.IsValid)
            {
                db.Entry(expense).State = EntityState.Modified;
                db.SaveChanges();

                TempData["SuccessMessage"] = "Expense updated successfully!";
                return RedirectToAction("Index", new { orderId = expense.OrderId });
            }

            ViewBag.OrderId = new SelectList(db.Orders.ToList(), "OrderId", "OrderId", expense.OrderId);
            return View(expense);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var expense = db.OrderExpenses.Include(x => x.Order).FirstOrDefault(x => x.OrderExpenseID == id);
            if (expense == null) return HttpNotFound();

            return View(expense);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var expense = db.OrderExpenses.Find(id);
            var orderId = expense.OrderId;

            db.OrderExpenses.Remove(expense);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Expense deleted successfully!";
            return RedirectToAction("Index", new { orderId = orderId });
        }

        public ActionResult OrderSummary(int id)
        {
            var order = db.Orders
                .Include(o => o.Client)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null) return HttpNotFound();

            var expenses = db.OrderExpenses
                .Where(x => x.OrderId == id)
                .OrderByDescending(x => x.ExpenseDate)
                .ToList();

            ViewBag.TotalExpense = expenses.Any() ? expenses.Sum(x => x.Amount) : 0;
            ViewBag.Order = order;

            return View(expenses);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}