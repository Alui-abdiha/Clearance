using ClearanceManagementSystem.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace ClearanceManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();

        public ActionResult Users()
        {
            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(_context));

            var users = _context.Users
                .Select(u => new
                {
                    UserId = u.Id,
                    Email = u.Email
                })
                .ToList();

            var model = users.Select(u => new UserRoles
            {
                UserId = u.UserId,
                Email = u.Email,
                Roles = userManager.GetRoles(u.UserId)
            }).ToList();

            ViewBag.AvailableRoles = new[]
            {
                "Admin",
                "Manager",
                "Accountant",
                "Operations",
                "Viewer"
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AssignRole(string userId, string roleName)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(roleName))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var allowedRoles = new[] { "Admin", "Manager", "Accountant", "Operations", "Viewer" };

            if (!allowedRoles.Contains(roleName))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Invalid role.");
            }

            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(_context));
            var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(_context));

            var user = userManager.FindById(userId);
            if (user == null)
            {
                return HttpNotFound("User not found.");
            }

            if (!roleManager.RoleExists(roleName))
            {
                roleManager.Create(new IdentityRole(roleName));
            }

            if (!userManager.IsInRole(userId, roleName))
            {
                userManager.AddToRole(userId, roleName);
            }

            TempData["Message"] = "Role assigned successfully!";
            return RedirectToAction("Users");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveRole(string userId, string roleName)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(roleName))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(_context));

            var user = userManager.FindById(userId);
            if (user == null)
            {
                return HttpNotFound("User not found.");
            }

            if (userManager.IsInRole(userId, roleName))
            {
                userManager.RemoveFromRole(userId, roleName);
            }

            TempData["Message"] = "Role removed successfully!";
            return RedirectToAction("Users");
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