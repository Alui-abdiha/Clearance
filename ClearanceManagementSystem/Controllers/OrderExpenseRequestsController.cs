using ClearanceManagementSystem.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
// using Rotativa;   // Uncomment if Rotativa is installed

namespace ClearanceManagementSystem.Controllers
{
    public class OrderExpenseRequestsController : Controller
    {
        private AppDbContext db = new AppDbContext();

        // GET: OrderExpenseRequests
        public ActionResult Index(int? orderId, string status)
        {
            var query = db.OrderExpenseRequests
                .Include(x => x.Order)
                .AsQueryable();

            if (orderId.HasValue)
            {
                query = query.Where(x => x.OrderId == orderId.Value);
                ViewBag.OrderId = orderId.Value;
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(x => x.Status == status);
                ViewBag.Status = status;
            }

            var data = query
                .OrderByDescending(x => x.RequestDate)
                .ToList();

            ViewBag.TotalAmount = data.Sum(x => x.Amount);

            return View(data);
        }

        // GET: OrderExpenseRequests/Create
        public ActionResult Create(int? orderId)
        {
            PopulateOrders(orderId);
            PopulateCategories();

            var model = new OrderExpenseRequest
            {
                OrderId = orderId ?? 0,
                RequestDate = DateTime.Now,
                Status = "Pending"
            };

            return View(model);
        }

        // POST: OrderExpenseRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(OrderExpenseRequest model)
        {
            if (ModelState.IsValid)
            {
                model.RequestDate = DateTime.Now;
                model.Status = "Pending";
                model.RequestedBy = User != null && User.Identity != null && User.Identity.IsAuthenticated
                    ? User.Identity.Name
                    : "Operationist";

                db.OrderExpenseRequests.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Expense request submitted successfully.";
                return RedirectToAction("Index", new { orderId = model.OrderId });
            }

            PopulateOrders(model.OrderId);
            PopulateCategories(model.Category);
            return View(model);
        }

        // GET: OrderExpenseRequests/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var request = db.OrderExpenseRequests
                .Include(x => x.Order)
                .FirstOrDefault(x => x.OrderExpenseRequestID == id);

            if (request == null)
                return HttpNotFound();

            return View(request);
        }

        // GET: OrderExpenseRequests/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var request = db.OrderExpenseRequests.Find(id);
            if (request == null)
                return HttpNotFound();

            if (request.Status != "Pending")
            {
                TempData["ErrorMessage"] = "Only pending requests can be edited.";
                return RedirectToAction("Index", new { orderId = request.OrderId });
            }

            PopulateOrders(request.OrderId);
            PopulateCategories(request.Category);
            return View(request);
        }

        // POST: OrderExpenseRequests/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(OrderExpenseRequest model)
        {
            var existing = db.OrderExpenseRequests.Find(model.OrderExpenseRequestID);
            if (existing == null)
                return HttpNotFound();

            if (existing.Status != "Pending")
            {
                TempData["ErrorMessage"] = "Only pending requests can be edited.";
                return RedirectToAction("Index", new { orderId = existing.OrderId });
            }

            if (ModelState.IsValid)
            {
                existing.OrderId = model.OrderId;
                existing.Category = model.Category;
                existing.Amount = model.Amount;
                existing.Description = model.Description;

                db.SaveChanges();

                TempData["SuccessMessage"] = "Expense request updated successfully.";
                return RedirectToAction("Index", new { orderId = existing.OrderId });
            }

            PopulateOrders(model.OrderId);
            PopulateCategories(model.Category);
            return View(model);
        }

        // GET: OrderExpenseRequests/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var request = db.OrderExpenseRequests
                .Include(x => x.Order)
                .FirstOrDefault(x => x.OrderExpenseRequestID == id);

            if (request == null)
                return HttpNotFound();

            return View(request);
        }

        // POST: OrderExpenseRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var request = db.OrderExpenseRequests.Find(id);
            if (request == null)
                return HttpNotFound();

            int orderId = request.OrderId;

            db.OrderExpenseRequests.Remove(request);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Expense request deleted successfully.";
            return RedirectToAction("Index", new { orderId = orderId });
        }

        // GET: OrderExpenseRequests/Approve/5
        public ActionResult Approve(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var request = db.OrderExpenseRequests
                .Include(x => x.Order)
                .FirstOrDefault(x => x.OrderExpenseRequestID == id);

            if (request == null)
                return HttpNotFound();

            return View(request);
        }

        // POST: OrderExpenseRequests/Approve/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Approve(int id, string reviewNote)
        {
            var request = db.OrderExpenseRequests.Find(id);
            if (request == null)
                return HttpNotFound();

            if (request.Status != "Pending")
            {
                TempData["ErrorMessage"] = "This request has already been reviewed.";
                return RedirectToAction("Index", new { orderId = request.OrderId });
            }

            request.Status = "Approved";
            request.ReviewNote = reviewNote;
            request.ReviewedBy = User != null && User.Identity != null && User.Identity.IsAuthenticated
                ? User.Identity.Name
                : "Admin";
            request.ReviewedDate = DateTime.Now;

            db.SaveChanges();

            TempData["SuccessMessage"] = "Expense request approved successfully.";
            return RedirectToAction("Index", new { orderId = request.OrderId });
        }

        // GET: OrderExpenseRequests/Reject/5
        public ActionResult Reject(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var request = db.OrderExpenseRequests
                .Include(x => x.Order)
                .FirstOrDefault(x => x.OrderExpenseRequestID == id);

            if (request == null)
                return HttpNotFound();

            return View(request);
        }

        // POST: OrderExpenseRequests/Reject/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reject(int id, string reviewNote)
        {
            var request = db.OrderExpenseRequests.Find(id);
            if (request == null)
                return HttpNotFound();

            if (request.Status != "Pending")
            {
                TempData["ErrorMessage"] = "This request has already been reviewed.";
                return RedirectToAction("Index", new { orderId = request.OrderId });
            }

            request.Status = "Rejected";
            request.ReviewNote = reviewNote;
            request.ReviewedBy = User != null && User.Identity != null && User.Identity.IsAuthenticated
                ? User.Identity.Name
                : "Admin";
            request.ReviewedDate = DateTime.Now;

            db.SaveChanges();

            TempData["SuccessMessage"] = "Expense request rejected successfully.";
            return RedirectToAction("Index", new { orderId = request.OrderId });
        }

        // GET: OrderExpenseRequests/Invoice/5
        public ActionResult Invoice(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var request = db.OrderExpenseRequests
                .Include(x => x.Order)
                .Include(x => x.Order.Client)
                .FirstOrDefault(x => x.OrderExpenseRequestID == id);

            if (request == null)
                return HttpNotFound();

            return View(request);
        }

        // GET: OrderExpenseRequests/InvoicePdf/5
        // Uncomment this if Rotativa is installed
        /*
        public ActionResult InvoicePdf(int id)
        {
            return new ActionAsPdf("Invoice", new { id = id })
            {
                FileName = "ExpenseRequest_" + id + ".pdf"
            };
        }
        */

        private void PopulateOrders(int? selectedOrderId = null)
        {
            ViewBag.OrderId = new SelectList(db.Orders.ToList(), "OrderId", "OrderId", selectedOrderId);
        }

        private void PopulateCategories(string selectedCategory = null)
        {
            var categories = new[]
            {
                "Transport",
                "Fuel",
                "Port Charges",
                "Customs",
                "Documentation",
                "Loading/Unloading",
                "Storage",
                "Insurance",
                "Other"
            };

            ViewBag.Category = new SelectList(categories, selectedCategory);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}