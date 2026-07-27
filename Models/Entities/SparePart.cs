using System.ComponentModel.DataAnnotations;

namespace TechAir_Backend_API.Models.Entities
{
    public class SparePart : AuditableEntity
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public int AvailableQuantity { get; set; }
        public int MinimumQuantity { get; set; }
        public decimal UnitCost { get; set; } 

        public bool IsSparePartActive{get; set;} = true;
    }
}