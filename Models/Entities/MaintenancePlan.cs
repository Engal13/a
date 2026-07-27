using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechAir_Backend_API.Models.Entities
{
    public class MaintenancePlan : AuditableEntity
    {
        [Key]
        public int Id { get; set; }

        public string MaintenancePlanName {get; set;} = string.Empty;

        public int FrequencyInDays { get; set; } 
        
        public DateTime? LastMaintenanceDate { get; set; }
        public DateTime? NextMaintenanceDate { get; set; }

        public bool IsPlanActive{get; set;} = true;

        public int AssetId { get; set; } 

        [ForeignKey("AssetId")]
        public Asset? Asset { get; set; }

        public int ComplexityLevel { get; set; }
    }
}