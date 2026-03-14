using ClearanceManagementSystem.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

//[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private ApplicationDbContext _context = new ApplicationDbContext();

    public ActionResult Users()
    {
        var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(_context));

        // Step 1: Load only DB properties (EF-safe)
        var users = _context.Users
            .Select(u => new
            {
                UserId = u.Id,
                Email = u.Email
            })
            .ToList();

        // Step 2: Build ViewModel and load roles in-memory
        var model = users.Select(u => new UserRoles
        {
            UserId = u.UserId,
            Email = u.Email,
            Roles = userManager.GetRoles(u.UserId)   // ✔ works
        }).ToList();

        return View(model);
    }



    // Assign role action
    public ActionResult AssignRole(string userId, string roleName)
    {
        var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(_context));

        if (!userManager.IsInRole(userId, roleName))
        {
            userManager.AddToRole(userId, roleName);
        }

        TempData["Message"] = "Role assigned successfully!";
        return RedirectToAction("Users");
    }
}
