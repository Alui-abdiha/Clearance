using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    [Table("PackingListUploads")]
    public class PackingListUpload
    {
        [Key]
        public int Id { get; set; }

        public string FileName { get; set; }
        public string FilePath { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.Now;
        public string Status { get; set; }

        public virtual ICollection<PackingListItem> Items { get; set; }
    }
}