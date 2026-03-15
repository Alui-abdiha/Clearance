using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    [Table("PackingListItems")]
    public class PackingListItem
    {
        [Key]
        public int Id { get; set; }

        public int PackingListUploadId { get; set; }

        [ForeignKey("PackingListUploadId")]
        public virtual PackingListUpload PackingListUpload { get; set; }

        public string RawDescription { get; set; }
        public string CleanedDescription { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; }

        public string HsCode { get; set; }
        public string CustomsCode { get; set; }

        public decimal UnitCustomValue { get; set; }
        public decimal ImportDutyRate { get; set; }

        public decimal CustomsValue { get; set; }
        public decimal ImportDutyAmount { get; set; }

        public bool Matched { get; set; }
        public bool NeedsManualReview { get; set; }
        public string AiAdvice { get; set; }
    }
}