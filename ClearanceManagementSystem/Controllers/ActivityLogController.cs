using ClearanceManagementSystem.Models;
using System.Linq;
using System.Web.Mvc;

namespace ClearanceManagementSystem.Controllers
{
    [Authorize]
    public class ActivityLogController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index(string module, string actionType, string userEmail)
        {
            var logs = db.ActivityLogs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(module))
                logs = logs.Where(x => x.Module == module);

            if (!string.IsNullOrWhiteSpace(actionType))
                logs = logs.Where(x => x.ActionType == actionType);

            if (!string.IsNullOrWhiteSpace(userEmail))
                logs = logs.Where(x => x.UserEmail.Contains(userEmail));

            var result = logs
                .OrderByDescending(x => x.CreatedAt)
                .Take(300)
                .ToList();

            return View(result);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}