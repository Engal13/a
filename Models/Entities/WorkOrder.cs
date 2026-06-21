using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechAir_Backend_API.Models.Entities
{
    public enum WorkOrderStatus
    {
        Pending,
        InProgress,
        PendingSparePart,
        Completed,
        Invoiced
    }

    public enum WorkOrderPriority
    {
        Low,
        Medium,
        High
    }

    public enum WorkOrderType
    {
        PreventiveMaintenance,
        Repair,
        Installation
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