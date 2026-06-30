using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechAir_Backend_API.Models.Entities
{
    public class MaintenancePlan
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string MaintenancePlanName {get; set;} = string.Empty;

        [Required]
        public int FrequencyInDays { get; set; } 
        
        public DateTime? LastMaintenanceDate { get; set; }
        public DateTime? NextMaintenanceDate { get; set; }

        public bool IsPlanActive{get; set;} = true;

        [Required]
        public int AssetId { get; set; } 

        [ForeignKey("AssetId")]
        public Asset? Asset { get; set; }


        [Required]
        [Range(1,4)]
        public int ComplexityLevel { get; set; }
    }
}