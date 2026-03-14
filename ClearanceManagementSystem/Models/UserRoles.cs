using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ClearanceManagementSystem.Models
{
    public class UserRoles
    {
        [Key]
        public int Id { get; set; }
            public string UserId { get; set; }
            public string Email { get; set; }
            public IList<string> Roles { get; set; }
        
    }
}