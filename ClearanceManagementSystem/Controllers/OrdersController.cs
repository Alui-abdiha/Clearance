using ClearanceManagementSystem.Helpers;
using ClearanceManagementSystem.Models;
using ClearanceManagementSystem.Services;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace ClearanceManagementSystem.Controllers
{
    public class OrdersController : Controller
    {
        private readonly AppDbContext db = new AppDbContext();

        // GET: Orders
        // GET: Orders
        public ActionResult Index(string search, int? clientId, int? shippingLineId, DateTime? fromDate, DateTime? toDate)
        {
            var query = db.Orders
                .Include(o => o.BillOfLading)
                .Include(o => o.Client)
                .Include(o => o.Container)
                .Include(o => o.ShippingLine)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(o =>
                    (o.Client != null && o.Client.ClientName.Contains(search)) ||
                    (o.BillOfLading != null && o.BillOfLading.BLNumber.Contains(search)) ||
                    (o.Container != null && o.Container.ContainerNumber.Contains(search)) ||
                    (o.ShippingLine != null && o.ShippingLine.LineName.Contains(search)) ||
                    o.OrderId.ToString().Contains(search)
                );
            }

            if (clientId.HasValue)
            {
                query = query.Where(o => o.ClientID == clientId.Value);
            }

            if (shippingLineId.HasValue)
            {
                query = query.Where(o => o.ShippingLineID == shippingLineId.Value);
            }

            if (fromDate.HasValue)
            {
                var startDate = fromDate.Value.Date;
                query = query.Where(o => o.OrderDate >= startDate);
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);
                query = query.Where(o => o.OrderDate < endDate);
            }

            ViewBag.ClientID = new SelectList(db.Clients.OrderBy(c => c.ClientName).ToList(), "ClientID", "ClientName", clientId);
            ViewBag.ShippingLineID = new SelectList(db.ShippingLines.OrderBy(s => s.LineName).ToList(), "ShippingLineID", "LineName", shippingLineId);

            ViewBag.Search = search;
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

            var orders = query
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }
        // GET: Orders/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var order = db.Orders
                .Include(o => o.Client)
                .Include(o => o.BillOfLading)
                .Include(o => o.Container)
                .Include(o => o.ShippingLine)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null)
                return HttpNotFound();

            return View(order);
        }

        // GET: Orders/Create
        public ActionResult Create()
        {
            LoadDropDowns();
            return View(new Order
            {
                OrderDate = DateTime.Today
            });
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Order order)
        {
            if (!IsValidForeignKeys(order))
            {
                ModelState.AddModelError("", "One or more selected records do not exist.");
            }

            if (ModelState.IsValid)
            {
                db.Orders.Add(order);
                db.SaveChanges();
                ActivityLogger.Log(
                        db,
                        HttpContext,
                        "Create",
                        "Orders",
                        order.OrderId.ToString(),
                        $"Created order #{order.OrderId} for client ID {order.ClientID}"
                    );

                TempData["SuccessMessage"] = "Order created successfully.";
                //var notifier = new NotificationService();
                //notifier.SendOrderCreated(order.OrderId);
                return RedirectToAction("Index");
            }

            LoadDropDowns(order);
            return View(order);
        }

        // GET: Orders/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var order = db.Orders.FirstOrDefault(o => o.OrderId == id);

            if (order == null)
                return HttpNotFound();

            LoadDropDowns(order);
            return View(order);
        }

        // POST: Orders/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Order order)
        {
            if (!IsValidForeignKeys(order))
            {
                ModelState.AddModelError("", "One or more selected records do not exist.");
            }

            if (ModelState.IsValid)
            {
                db.Entry(order).State = EntityState.Modified;
                db.SaveChanges();
                ActivityLogger.Log(
                    db,
                    HttpContext,
                    "Edit",
                    "Orders",
                    order.OrderId.ToString(),
                    $"Updated order #{order.OrderId}"
                );

                TempData["SuccessMessage"] = "Order updated successfully.";
                return RedirectToAction("Index");
            }

            LoadDropDowns(order);
            return View(order);
        }

        // GET: Orders/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var order = db.Orders
                .Include(o => o.Client)
                .Include(o => o.BillOfLading)
                .Include(o => o.Container)
                .Include(o => o.ShippingLine)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null)
                return HttpNotFound();

            return View(order);
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var order = db.Orders.Find(id);

            if (order == null)
                return HttpNotFound();

            db.Orders.Remove(order);
            db.SaveChanges();
            ActivityLogger.Log(
                    db,
                    HttpContext,
                    "Delete",
                    "Orders",
                    id.ToString(),
                    $"Deleted order #{id}"
                );
        

        TempData["SuccessMessage"] = "Order deleted successfully.";
            return RedirectToAction("Index");
        }

        private void LoadDropDowns(Order order = null)
        {
            ViewBag.ClientID = new SelectList(
                db.Clients.OrderBy(c => c.ClientName).ToList(),
                "ClientID",
                "ClientName",
                order?.ClientID
            );

            ViewBag.BLID = new SelectList(
                db.BillOfLadings.OrderBy(b => b.BLNumber).ToList(),
                "BLID",
                "BLNumber",
                order?.BLID
            );

            ViewBag.ContainerID = new SelectList(
                db.Containers.OrderBy(c => c.ContainerNumber).ToList(),
                "ContainerID",
                "ContainerNumber",
                order?.ContainerID
            );

            ViewBag.ShippingLineID = new SelectList(
                db.ShippingLines.OrderBy(s => s.LineName).ToList(),
                "ShippingLineID",
                "LineName",
                order?.ShippingLineID
            );
        }

        private bool IsValidForeignKeys(Order order)
        {
            if (order == null)
                return false;

            bool clientExists = db.Clients.Any(c => c.ClientID == order.ClientID);
            bool blExists = db.BillOfLadings.Any(b => b.BLID == order.BLID);
            bool containerExists = db.Containers.Any(c => c.ContainerID == order.ContainerID);
            bool shippingLineExists = db.ShippingLines.Any(s => s.ShippingLineID == order.ShippingLineID);

            return clientExists && blExists && containerExists && shippingLineExists;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}