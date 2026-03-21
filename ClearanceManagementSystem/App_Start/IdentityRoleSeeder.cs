using ClearanceManagementSystem.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace ClearanceManagementSystem
{
    public static class IdentityRoleSeeder
    {
        public static void Seed()
        {
            using (var context = new ApplicationDbContext())
            {
                var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));

                string[] roles =
                {
                    "Admin",
                    "Manager",
                    "Accountant",
                    "Operations",
                    "Viewer"
                };

                foreach (var role in roles)
                {
                    if (!roleManager.RoleExists(role))
                    {
                        roleManager.Create(new IdentityRole(role));
                    }
                }
            }
        }
    }
}