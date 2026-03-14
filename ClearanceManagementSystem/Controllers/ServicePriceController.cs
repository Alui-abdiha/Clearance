using ClearanceManagementSystem.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace ClearanceManagementSystem.Controllers
{
    public class ServicePriceController : Controller
    {
        private AppDbContext _context = new AppDbContext();

        public ServicePriceController()
        {
            // Disable proxy creation to avoid DynamicProxies issues
            _context.Configuration.ProxyCreationEnabled = false;
            _context.Configuration.LazyLoadingEnabled = false;
        }

        // GET: Manage prices for a specific service
        public ActionResult ManagePrices(int serviceId)
        {
            var service = _context.Services
                .Include(s => s.ServiceFees)
                .AsNoTracking() // Don't track changes
                .FirstOrDefault(s => s.ServiceID == serviceId);

            if (service == null)
            {
                return HttpNotFound();
            }

            // Create a simple object to avoid proxy issues
            ViewBag.ServiceName = service.Name;
            ViewBag.ServiceBaseFee = service.BaseFee;
            ViewBag.ServiceId = service.ServiceID;

            var serviceFees = _context.ServiceFees
                .Where(sf => sf.ServiceID == serviceId)
                .AsNoTracking()
                .ToList();

            return View(serviceFees);
        }

        // GET: Create price for a service
        public ActionResult CreatePrice(int serviceId)
        {
            var service = _context.Services
                .AsNoTracking()
                .FirstOrDefault(s => s.ServiceID == serviceId);

            if (service == null)
            {
                TempData["ErrorMessage"] = "Service not found";
                return RedirectToAction("Index", "Service");
            }

            ViewBag.ServiceName = service.Name;
            ViewBag.ServiceId = serviceId;
            ViewBag.ContainerSizes = new SelectList(new[]
            {
                "20FT", "40FT", "40FTHC", "45FT"
            });

            var serviceFee = new ServiceFee
            {
                ServiceID = serviceId
            };

            return View(serviceFee);
        }

        // POST: Create price for a service
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreatePrice(ServiceFee serviceFee)
        {
            if (ModelState.IsValid)
            {
                _context.ServiceFees.Add(serviceFee);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Price added successfully!";
                return RedirectToAction("ManagePrices", new { serviceId = serviceFee.ServiceID });
            }

            // Repopulate ViewBag if validation fails
            var service = _context.Services
                .AsNoTracking()
                .FirstOrDefault(s => s.ServiceID == serviceFee.ServiceID);

            if (service != null)
            {
                ViewBag.ServiceName = service.Name;
            }

            ViewBag.ContainerSizes = new SelectList(new[]
            {
                "20FT", "40FT", "40FTHC", "45FT"
            });

            return View(serviceFee);
        }

        // GET: Edit price
        public ActionResult EditPrice(int id)
        {
            var serviceFee = _context.ServiceFees
                .AsNoTracking()
                .FirstOrDefault(sf => sf.ServiceFeeID == id);

            if (serviceFee == null)
            {
                return HttpNotFound();
            }

            // ADD THIS — load list of all services
            ViewBag.ServiceID = new SelectList(
                _context.Services.AsNoTracking().ToList(),
                "ServiceID",
                "Name",
                serviceFee.ServiceID
            );

            ViewBag.ContainerSizes = new SelectList(new[]
            {
        "20FT", "40FT", "40FTHC", "45FT"
    }, serviceFee.ContainerSize);

            return View(serviceFee);
        }


        // POST: Edit price
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditPrice(ServiceFee serviceFee)
        {
            if (ModelState.IsValid)
            {
                _context.Entry(serviceFee).State = EntityState.Modified;
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Price updated successfully!";
                return RedirectToAction("ManagePrices", new { serviceId = serviceFee.ServiceID });
            }

            // Re-populate dropdown on validation errors
            ViewBag.ServiceID = new SelectList(
                _context.Services.AsNoTracking().ToList(),
                "ServiceID",
                "Name",
                serviceFee.ServiceID
            );

            ViewBag.ContainerSizes = new SelectList(new[]
            {
        "20FT", "40FT", "40FTHC", "45FT"
    }, serviceFee.ContainerSize);

            return View(serviceFee);
        }

        // GET: Delete price
        public ActionResult DeletePrice(int id)
        {
            var serviceFee = _context.ServiceFees
                .AsNoTracking()
                .FirstOrDefault(sf => sf.ServiceFeeID == id);

            if (serviceFee == null)
            {
                return HttpNotFound();
            }

            return View(serviceFee);
        }

        // POST: Delete price
        [HttpPost, ActionName("DeletePrice")]
        [ValidateAntiForgeryToken]
        public ActionResult DeletePriceConfirmed(int id)
        {
            var serviceFee = _context.ServiceFees.Find(id);
            if (serviceFee != null)
            {
                var serviceId = serviceFee.ServiceID;
                _context.ServiceFees.Remove(serviceFee);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Price deleted successfully!";
                return RedirectToAction("ManagePrices", new { serviceId = serviceId });
            }

            return RedirectToAction("Index", "Service");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}