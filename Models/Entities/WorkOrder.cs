using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TechAir_Backend_API.Models.JoinTables;

namespace TechAir_Backend_API.Models.Entities
{
    public enum WorkOrderStatus
    {
        Pending = 1,
        InProgress = 2,
        PendingSparePart = 3,
        Completed = 4,
        Invoiced = 5,
        Cancelled = 6
    }

    public enum WorkOrderPriority
    {
        Low = 1,
        Medium = 2,
        High = 3
    }

    public enum WorkOrderType
    {
        PreventiveMaintenance = 1,
        Repair = 2,
        Installation = 3
    }

    public class WorkOrder : AuditableEntity
    {
        [Key]
        public int Id { get; set; }    

        public string Description { get; set; } = string.Empty;    

        public WorkOrderType Type { get; set; }
        public WorkOrderPriority Priority { get; set; } = WorkOrderPriority.Medium;
        public WorkOrderStatus Status { get; set; } = WorkOrderStatus.Pending;
        public DateTime? CompletionDate { get; set; } 

        public List<WorkOrderTechnician>? WorkOrderTechnicians{get; set;}

        public int ComplexityLevel { get; set; }

        public int? MaintenancePlanId{get; set;}

        [ForeignKey("MaintenancePlanId")]
        public MaintenancePlan? MaintenancePlan{get; set;}

        public int ClientId {get; set;}

        [ForeignKey("ClientId")]
        public Client? Client{get; set;}

        public int AssetId { get; set; }

        [ForeignKey("AssetId")]
        public Asset? Asset { get; set; }
    }
}