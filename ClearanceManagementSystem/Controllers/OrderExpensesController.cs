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
                .Include(x => x.Attachments)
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
            return View(new OrderExpense { ExpenseDate = DateTime.Now });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(OrderExpense model, HttpPostedFileBase uploadFile)
        {
            if (ModelState.IsValid)
            {
                model.CreatedAt = DateTime.Now;
                db.OrderExpenses.Add(model);
                db.SaveChanges();

                if (uploadFile != null && uploadFile.ContentLength > 0)
                {
                    SaveAttachment(model.OrderExpenseID, uploadFile);
                }

                SaveExpenseTransaction(model);

                TempData["SuccessMessage"] = "Expense saved successfully.";
                return RedirectToAction("Index", new { orderId = model.OrderId });
            }

            ViewBag.OrderId = new SelectList(db.Orders.ToList(), "OrderId", "OrderId", model.OrderId);
            return View(model);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var expense = db.OrderExpenses
                .Include(x => x.Attachments)
                .FirstOrDefault(x => x.OrderExpenseID == id);

            if (expense == null) return HttpNotFound();

            ViewBag.OrderId = new SelectList(db.Orders.ToList(), "OrderId", "OrderId", expense.OrderId);
            return View(expense);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(OrderExpense model, HttpPostedFileBase uploadFile)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model).State = EntityState.Modified;
                db.SaveChanges();

                if (uploadFile != null && uploadFile.ContentLength > 0)
                {
                    SaveAttachment(model.OrderExpenseID, uploadFile);
                }

                UpdateExpenseTransaction(model);

                TempData["SuccessMessage"] = "Expense updated successfully.";
                return RedirectToAction("Index", new { orderId = model.OrderId });
            }

            ViewBag.OrderId = new SelectList(db.Orders.ToList(), "OrderId", "OrderId", model.OrderId);
            return View(model);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var expense = db.OrderExpenses
                .Include(x => x.Attachments)
                .FirstOrDefault(x => x.OrderExpenseID == id);

            if (expense == null) return HttpNotFound();

            return View(expense);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var expense = db.OrderExpenses.Include(x => x.Attachments)
                .FirstOrDefault(x => x.OrderExpenseID == id);

            if (expense == null) return HttpNotFound();

            int orderId = expense.OrderId;

            foreach (var file in expense.Attachments.ToList())
            {
                var fullPath = Server.MapPath(file.FilePath);
                if (System.IO.File.Exists(fullPath))
                    System.IO.File.Delete(fullPath);

                db.ExpenseAttachments.Remove(file);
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

        private void SaveAttachment(int orderExpenseId, HttpPostedFileBase file)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
            string ext = Path.GetExtension(file.FileName)?.ToLower();

            if (!allowedExtensions.Contains(ext))
                return;

            string folder = "~/Uploads/Expenses/";
            string physicalFolder = Server.MapPath(folder);

            if (!Directory.Exists(physicalFolder))
                Directory.CreateDirectory(physicalFolder);

            string newFileName = $"{Guid.NewGuid()}{ext}";
            string physicalPath = Path.Combine(physicalFolder, newFileName);
            file.SaveAs(physicalPath);

            var attachment = new ExpenseAttachment
            {
                OrderExpenseID = orderExpenseId,
                FileName = Path.GetFileName(file.FileName),
                FilePath = folder + newFileName,
                FileType = file.ContentType,
                FileSize = file.ContentLength,
                UploadedAt = DateTime.Now
            };

            db.ExpenseAttachments.Add(attachment);
            db.SaveChanges();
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
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }

    public class ExpenseCategorySummary
    {
        public string Category { get; set; }
        public decimal Total { get; set; }
    }
}