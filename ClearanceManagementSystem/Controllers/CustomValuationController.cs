using ClearanceManagementSystem.Models;
using ClearanceManagementSystem.Services;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ClearanceManagementSystem.Controllers
{
    public class CustomValuationController : Controller
    {
        private readonly CustomValuationImportService _importService
            = new CustomValuationImportService();
        public ActionResult List()
        {
            using (var db = new AppDbContext())
            {
                var data = db.CustomValuationReferences.ToList();
                return View(data);
            }
        }
        [HttpGet]
        public ActionResult Import()
        {
            var model = new CustomValuationImportViewModel
            {
                ReplaceExisting = false
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Import(HttpPostedFileBase file, bool replaceExisting = false)
        {
            var model = new CustomValuationImportViewModel
            {
                ReplaceExisting = replaceExisting
            };

            if (file == null || file.ContentLength == 0)
            {
                ModelState.AddModelError("", "Please select an Excel file.");
                return View(model);
            }

            try
            {
                // call your service here
                // _importService.ImportFromExcel(file.InputStream, replaceExisting);

                TempData["Success"] = "Valuation book imported successfully.";
                return RedirectToAction("Index");
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        public ActionResult Index()
        {
            return View();
        }
    }
}