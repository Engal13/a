using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechAir_Backend_API.Models.Entities
{
    public enum WorkOrderStatus
    {
        Pending = 1,
        InProgress = 2,
        PendingSparePart = 3,
        Completed = 4,
        Invoiced = 5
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

    public class WorkOrder
    {
        [Key]
        public int Id { get; set; }    

        [Required]
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;    

        [Required]
        public WorkOrderType Type { get; set; }
        public WorkOrderPriority Priority { get; set; } = WorkOrderPriority.Medium;
        public WorkOrderStatus Status { get; set; } = WorkOrderStatus.Pending;

        public DateTime CreationDate { get; set; } = DateTime.UtcNow;
        public DateTime? CompletionDate { get; set; } 

        public int? MaintenancePlanId{get; set;}

        [ForeignKey("MaintenancePlanId")]
        public MaintenancePlan? MaintenancePlan{get; set;}

        [Required]
        public int ClientId {get; set;}

        [ForeignKey("ClientId")]
        public Client? Client{get; set;}

        [Required]
        public int AssetId { get; set; }

        [ForeignKey("AssetId")]
        public Asset? Asset { get; set; }
    }
}