using ClearanceManagementSystem.Models;
using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace ClearanceManagementSystem.Controllers
{
    public class OrderExpensesController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index(int? orderId)
        {
            var query = db.OrderExpenses
                .Include(x => x.Order)
                .AsQueryable();

            if (orderId.HasValue)
            {
                query = query.Where(x => x.OrderId == orderId.Value);
                ViewBag.OrderId = orderId.Value;
            }

            var data = query
                .OrderByDescending(x => x.ExpenseDate)
                .ToList();

            ViewBag.TotalExpense = data.Sum(x => x.Amount);

            return View(data);
        }

        public ActionResult Create(int? orderId)
        {
            ViewBag.OrderId = new SelectList(db.Orders.ToList(), "OrderId", "OrderId", orderId);

            return View(new OrderExpense
            {
                OrderId = orderId ?? 0,
                ExpenseDate = DateTime.Now
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(OrderExpense model, HttpPostedFileBase receiptFile)
        {
            if (receiptFile != null && receiptFile.ContentLength > 0)
            {
                string originalFileName = Path.GetFileName(receiptFile.FileName);
                string extension = Path.GetExtension(receiptFile.FileName)?.ToLower();

                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("", "Only JPG, JPEG, PNG, and PDF files are allowed.");
                }
                else
                {
                    string folder = Server.MapPath("~/Uploads/Receipts/");
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    string uniqueFileName = Guid.NewGuid().ToString() + extension;
                    string fullPath = Path.Combine(folder, uniqueFileName);
                    receiptFile.SaveAs(fullPath);

                    model.ReceiptFileName = originalFileName;
                    model.ReceiptFilePath = "/Uploads/Receipts/" + uniqueFileName;
                }
            }

            if (ModelState.IsValid)
            {
                model.CreatedAt = DateTime.Now;

                db.OrderExpenses.Add(model);
                db.SaveChanges();

                SaveExpenseTransaction(model);

                TempData["SuccessMessage"] = "Expense saved successfully.";
                return RedirectToAction("Index", new { orderId = model.OrderId });
            }

            ViewBag.OrderId = new SelectList(db.Orders.ToList(), "OrderId", "OrderId", model.OrderId);
            return View(model);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var expense = db.OrderExpenses.FirstOrDefault(x => x.OrderExpenseID == id);

            if (expense == null)
                return HttpNotFound();

            ViewBag.OrderId = new SelectList(db.Orders.ToList(), "OrderId", "OrderId", expense.OrderId);
            return View(expense);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(OrderExpense model, HttpPostedFileBase receiptFile)
        {
            var existingExpense = db.OrderExpenses.FirstOrDefault(x => x.OrderExpenseID == model.OrderExpenseID);

            if (existingExpense == null)
                return HttpNotFound();

            if (receiptFile != null && receiptFile.ContentLength > 0)
            {
                string originalFileName = Path.GetFileName(receiptFile.FileName);
                string extension = Path.GetExtension(receiptFile.FileName)?.ToLower();

                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("", "Only JPG, JPEG, PNG, and PDF files are allowed.");
                }
                else
                {
                    string folder = Server.MapPath("~/Uploads/Receipts/");
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    if (!string.IsNullOrEmpty(existingExpense.ReceiptFilePath))
                    {
                        string oldFullPath = Server.MapPath(existingExpense.ReceiptFilePath);
                        if (System.IO.File.Exists(oldFullPath))
                        {
                            System.IO.File.Delete(oldFullPath);
                        }
                    }

                    string uniqueFileName = Guid.NewGuid().ToString() + extension;
                    string fullPath = Path.Combine(folder, uniqueFileName);
                    receiptFile.SaveAs(fullPath);

                    existingExpense.ReceiptFileName = originalFileName;
                    existingExpense.ReceiptFilePath = "/Uploads/Receipts/" + uniqueFileName;
                }
            }

            if (ModelState.IsValid)
            {
                existingExpense.OrderId = model.OrderId;
                existingExpense.ExpenseCategory = model.ExpenseCategory;
                existingExpense.Title = model.Title;
                existingExpense.Description = model.Description;
                existingExpense.Amount = model.Amount;
                existingExpense.PaymentMethod = model.PaymentMethod;
                existingExpense.ReferenceNo = model.ReferenceNo;
                existingExpense.PaidTo = model.PaidTo;
                existingExpense.ExpenseDate = model.ExpenseDate;

                db.SaveChanges();

                UpdateExpenseTransaction(existingExpense);

                TempData["SuccessMessage"] = "Expense updated successfully.";
                return RedirectToAction("Index", new { orderId = existingExpense.OrderId });
            }

            ViewBag.OrderId = new SelectList(db.Orders.ToList(), "OrderId", "OrderId", model.OrderId);
            return View(model);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var expense = db.OrderExpenses
                .Include(x => x.Order)
                .FirstOrDefault(x => x.OrderExpenseID == id);

            if (expense == null)
                return HttpNotFound();

            return View(expense);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var expense = db.OrderExpenses.FirstOrDefault(x => x.OrderExpenseID == id);

            if (expense == null)
                return HttpNotFound();

            int orderId = expense.OrderId;

            if (!string.IsNullOrEmpty(expense.ReceiptFilePath))
            {
                string fullPath = Server.MapPath(expense.ReceiptFilePath);
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }

            RemoveExpenseTransaction(expense.OrderExpenseID);

            db.OrderExpenses.Remove(expense);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Expense deleted successfully.";
            return RedirectToAction("Index", new { orderId = orderId });
        }

        public ActionResult MonthlyReport(int? year, int? month)
        {
            int selectedYear = year ?? DateTime.Now.Year;
            int selectedMonth = month ?? DateTime.Now.Month;

            var data = db.OrderExpenses
                .Include(x => x.Order)
                .Where(x => x.ExpenseDate.Year == selectedYear && x.ExpenseDate.Month == selectedMonth)
                .OrderByDescending(x => x.ExpenseDate)
                .ToList();

            ViewBag.Year = selectedYear;
            ViewBag.Month = selectedMonth;
            ViewBag.TotalExpense = data.Sum(x => x.Amount);

            var categoryTotals = data
                .GroupBy(x => x.ExpenseCategory)
                .Select(g => new ExpenseCategorySummary
                {
                    Category = g.Key,
                    Total = g.Sum(x => x.Amount)
                })
                .OrderByDescending(x => x.Total)
                .ToList();

            ViewBag.CategoryTotals = categoryTotals;

            return View(data);
        }

        private void SaveExpenseTransaction(OrderExpense expense)
        {
            if (db.AccountingTransactions == null) return;

            db.AccountingTransactions.Add(new AccountingTransaction
            {
                TransactionDate = expense.ExpenseDate,
                TransactionType = "Expense",
                SourceType = "OrderExpense",
                SourceId = expense.OrderExpenseID,
                OrderId = expense.OrderId,
                Description = expense.Title,
                Category = expense.ExpenseCategory,
                Amount = expense.Amount,
                PaymentMethod = expense.PaymentMethod,
                CreatedAt = DateTime.Now
            });

            db.SaveChanges();
        }

        private void UpdateExpenseTransaction(OrderExpense expense)
        {
            if (db.AccountingTransactions == null) return;

            var tx = db.AccountingTransactions
                .FirstOrDefault(x => x.SourceType == "OrderExpense" && x.SourceId == expense.OrderExpenseID);

            if (tx != null)
            {
                tx.TransactionDate = expense.ExpenseDate;
                tx.OrderId = expense.OrderId;
                tx.Description = expense.Title;
                tx.Category = expense.ExpenseCategory;
                tx.Amount = expense.Amount;
                tx.PaymentMethod = expense.PaymentMethod;

                db.SaveChanges();
            }
        }

        private void RemoveExpenseTransaction(int orderExpenseId)
        {
            if (db.AccountingTransactions == null) return;

            var tx = db.AccountingTransactions
                .FirstOrDefault(x => x.SourceType == "OrderExpense" && x.SourceId == orderExpenseId);

            if (tx != null)
            {
                db.AccountingTransactions.Remove(tx);
                db.SaveChanges();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }

    public class ExpenseCategorySummary
    {
        public string Category { get; set; }
        public decimal Total { get; set; }
    }
}