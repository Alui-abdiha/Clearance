using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ClearanceManagementSystem.Models;

namespace ClearanceManagementSystem.Controllers
{
    public class ShippingLineController : Controller
    {
        private AppDbContext db = new AppDbContext();

        // GET: ShippingLine
        public ActionResult Index()
        {
            return View(db.ShippingLines.ToList());
        }

        // GET: ShippingLine/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ShippingLine shippingLine = db.ShippingLines.Find(id);
            if (shippingLine == null)
            {
                return HttpNotFound();
            }
            return View(shippingLine);
        }

        // GET: ShippingLine/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ShippingLine/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ShippingLineID,LineName,BaseRate,Slab1_Day,Slab1_Price,Slab2_Day,Slab2_Price")] ShippingLine shippingLine)
        {
            if (ModelState.IsValid)
            {
                db.ShippingLines.Add(shippingLine);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(shippingLine);
        }

        // GET: ShippingLine/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ShippingLine shippingLine = db.ShippingLines.Find(id);
            if (shippingLine == null)
            {
                return HttpNotFound();
            }
            return View(shippingLine);
        }

        // POST: ShippingLine/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ShippingLineID,LineName,BaseRate,Slab1_Day,Slab1_Price,Slab2_Day,Slab2_Price")] ShippingLine shippingLine)
        {
            if (ModelState.IsValid)
            {
                db.Entry(shippingLine).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(shippingLine);
        }

        // GET: ShippingLine/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ShippingLine shippingLine = db.ShippingLines.Find(id);
            if (shippingLine == null)
            {
                return HttpNotFound();
            }
            return View(shippingLine);
        }

        // POST: ShippingLine/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            ShippingLine shippingLine = db.ShippingLines.Find(id);
            db.ShippingLines.Remove(shippingLine);
            db.SaveChanges();
            return RedirectToAction("Index");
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
