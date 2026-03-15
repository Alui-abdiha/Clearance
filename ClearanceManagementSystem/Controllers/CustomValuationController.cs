using ClearanceManagementSystem.Services;
using System.Web.Mvc;

namespace ClearanceManagementSystem.Controllers
{
    public class CustomValuationController : Controller
    {
        private readonly CustomValuationImportService _importService
            = new CustomValuationImportService();

        public ActionResult Import()
        {
            return View();
        }
    }
}