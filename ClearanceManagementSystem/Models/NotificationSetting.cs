using System.ComponentModel.DataAnnotations;

namespace ClearanceManagementSystem.Models
{
    public class NotificationSetting
    {
        [Key]
        public int NotificationSettingID { get; set; }

        [Required]
        [StringLength(100)]
        public string EventName { get; set; }

        public bool EnableSMS { get; set; }
        public bool EnableWhatsApp { get; set; }
        public bool EnableEmail { get; set; }
    }
}