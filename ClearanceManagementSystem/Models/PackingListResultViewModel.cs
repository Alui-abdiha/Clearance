using System.Collections.Generic;

namespace ClearanceManagementSystem.Models
{
    public class PackingListResultViewModel
    {
        public int UploadId { get; set; }
        public string FileName { get; set; }

        public List<PackingListItem> Items { get; set; }

        public decimal TotalCustomsValue { get; set; }
        public decimal TotalImportDuty { get; set; }
        public int TotalItems { get; set; }
        public int UnmatchedItems { get; set; }
    }
}