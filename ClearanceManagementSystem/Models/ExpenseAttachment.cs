using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    [Table("ExpenseAttachments")]
    public class ExpenseAttachment
    {
        [Key]
        public int ExpenseAttachmentID { get; set; }

        [Required]
        public int OrderExpenseID { get; set; }

        [ForeignKey("OrderExpenseID")]
        public virtual OrderExpense OrderExpense { get; set; }

        [Required]
        [StringLength(255)]
        public string FileName { get; set; }

        [Required]
        [StringLength(500)]
        public string FilePath { get; set; }

        [StringLength(50)]
        public string FileType { get; set; }

        public long? FileSize { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.Now;
    }
}