using System.ComponentModel.DataAnnotations;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.Models;

namespace TechAir_Backend_API.DTO
{
    public class SparePartsDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int AvailableQuantity { get; set; }
        public int MinimumQuantity { get; set; }
        public decimal UnitCost { get; set; }
    }

    public class CreateSparePartsDTO
    {
        [Required(ErrorMessage = "Spare part name can't be empty")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Available quantity can't be negative")]
        public int AvailableQuantity { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Minimum quantity can't be negative")]
        public int MinimumQuantity { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Unit cost must be greater than 0")]
        public decimal UnitCost { get; set; }
    }

    public class UpdateSparePartsDTO
    {
        [Required(ErrorMessage = "Spare part name can't be empty")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Available quantity can't be negative")]
        public int AvailableQuantity { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Minimum quantity can't be negative")]
        public int MinimumQuantity { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Unit cost must be greater than 0")]
        public decimal UnitCost { get; set; }
    }

    public class WorkOrderSparePartDTO
    {
        public Dictionary<int, int> SparePartsUsed {get; set;} = new();
    }
}