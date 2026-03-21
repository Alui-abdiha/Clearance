using ClearanceManagementSystem.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Web;

namespace ClearanceManagementSystem.Helpers
{
    public static class ActivityLogger
    {
        public static void Log(
            AppDbContext db,
            HttpContextBase httpContext,
            string actionType,
            string module,
            string recordId,
            string description)
        {
            try
            {
                var userId = httpContext?.User?.Identity?.GetUserId();
                var userEmail = httpContext?.User?.Identity?.Name;

                var log = new ActivityLog
                {
                    UserId = userId,
                    UserEmail = string.IsNullOrWhiteSpace(userEmail) ? "Anonymous" : userEmail,
                    ActionType = actionType,
                    Module = module,
                    RecordId = recordId,
                    Description = description,
                    IPAddress = httpContext?.Request?.UserHostAddress,
                    Url = httpContext?.Request?.RawUrl,
                    CreatedAt = DateTime.Now
                };

                db.ActivityLogs.Add(log);
                db.SaveChanges();
            }
            catch
            {
                // keep silent so logging never breaks business action
            }
        }
    }
}