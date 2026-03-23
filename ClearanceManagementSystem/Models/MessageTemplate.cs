using System;
using System.ComponentModel.DataAnnotations;

namespace ClearanceManagementSystem.Models
{
    public class MessageTemplate
    {
        [Key]
        public int TemplateID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(100)]
        public string EventName { get; set; }

        [Required]
        [StringLength(20)]
        public string Channel { get; set; }

        [StringLength(250)]
        public string Subject { get; set; }

        [Required]
        public string Body { get; set; }

        public bool IsActive { get; set; } = true;
        

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}