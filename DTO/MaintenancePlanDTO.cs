using System.ComponentModel.DataAnnotations;

namespace TechAir_Backend_API.DTO
{
    public class CreateMaintenancePlanDTO
    {
        [Required(ErrorMessage = "Maintenance plan name can't be empty")]
        [MaxLength(100)]
        public string MaintenancePlanName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Frequency in days is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Frequency must be at least 1 day")]
        public int FrequencyInDays { get; set; }

        public DateTime? LastMaintenanceDate { get; set; }
        public DateTime NextMaintenanceDate { get; set; }

        [Required(ErrorMessage = "AssetId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "AssetId must reference a valid asset")]
        public int AssetId { get; set; }

        [Required(ErrorMessage = "Complexity level is required")]
        [Range(1, 4, ErrorMessage = "Complexity level must be between 1 and 4")]
        public int ComplexityLevel { get; set; }
    }

    public class MaintenancePlanDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int FrequencyInDays { get; set; }
        public DateTime? LastMaintenanceDate { get; set; }
        public DateTime? NextMaintenanceDate { get; set; }
    }

    public class UpdateMaintenancePlanDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "Frequency must be at least 1 day")]
        public int FrequencyInDays { get; set; }

        public DateTime? LastMaintenanceDate { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "AssetId must reference a valid asset")]
        public int AssetId { get; set; }

        public bool IsPlanActive { get; set; }
    }
}