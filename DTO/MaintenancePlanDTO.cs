using System.ComponentModel.DataAnnotations;

namespace TechAir_Backend_API.DTO
{

    public class CreateMaintenancePlanDTO
    {
        [Required]
        [MaxLength(100)]
        public string MaintenancePlanName{get; set;} = string.Empty;

        [Required]
        public int FrequencyInDays { get; set; } 
        
        public DateTime? LastMaintenanceDate { get; set; }
        public DateTime NextMaintenanceDate { get; set; }

        [Required]
        public int AssetId { get; set; } 

    }
    public class MaintenancePlanDTO
    {
        public int Id { get; set; }

        public string Name {get; set;} = string.Empty;

        public int FrequencyInDays { get; set; } 
        
        public DateTime? LastMaintenanceDate { get; set; }
        public DateTime? NextMaintenanceDate { get; set; }
    }

    public class UpdateMaintenancePlanDTO
    {
        public int FrequencyInDays { get; set; } 
        public DateTime? LastMaintenanceDate { get; set; }
        public int AssetId { get; set; } 

        public bool IsPlanActive {get; set;}
    }
    
}