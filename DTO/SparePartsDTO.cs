using System.ComponentModel.DataAnnotations;
using System.Runtime.Versioning;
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
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        public int AvailableQuantity { get; set; }
        public int MinimumQuantity { get; set; }
        public decimal UnitCost { get; set; } 
    }

    public class UpdateSparePartsDTO
    {  
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        public int AvailableQuantity { get; set; }
        public int MinimumQuantity { get; set; }
        public decimal UnitCost { get; set; } 
    }
}