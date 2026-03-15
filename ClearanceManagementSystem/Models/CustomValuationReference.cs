using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearanceManagementSystem.Models
{
    [Table("CustomValuationReferences")]
    public class CustomValuationReference
    {
        [Key]
        public int Id { get; set; }

        public string ItemName { get; set; }

        public string Keywords { get; set; }

        public string HsCode { get; set; }

        public string Category { get; set; }

        public decimal UnitCustomValue { get; set; }

        public string UnitOfMeasure { get; set; }

        public decimal ImportDutyRate { get; set; }

        public bool IsActive { get; set; }
    }
}