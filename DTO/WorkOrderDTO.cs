using System.ComponentModel.DataAnnotations;
using System.Runtime.Versioning;
using TechAir_Backend_API.Models.Entities;

namespace TechAir_Backend_API.DTO
{
    public class CreateWorkOrderDTO
    {     

        [Required]
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;    

        [Required]
        public WorkOrderType Type { get; set; }
        public WorkOrderPriority Priority { get; set; } = WorkOrderPriority.Medium;
        public WorkOrderStatus Status { get; set; } = WorkOrderStatus.Pending;

        public DateTime CreationDate { get; set; } = DateTime.UtcNow;
        public DateTime CompletionDate { get; set; } 

        public int? MaintenancePlanId {get; set;}


        [Required]
        public int ClientId {get; set;}
        [Required]
        public int AssetId { get; set; }
    }

    public class WorkOrderDetailDTO
    {
        public int Id {get; set;}

        public string Description{get; set;} = string.Empty;
        public WorkOrderType Type {get; set;}
        public WorkOrderStatus Status {get; set;}
        public WorkOrderPriority Priority {get; set;}

        public DateTime CreationDate { get; set; } 
        public DateTime? CompletionDate { get; set; } 
        public int ZoneId{get; set;}
        public string ZoneName{get; set;} = string.Empty;
        public string ExactAddress { get; set; } = string.Empty;
        public string ReferencePoint {get; set;} = string.Empty;

        public int? MaintenancePlanId {get; set;}
        public string? MaintenancePlanName {get; set;}
        
        public int ClientId {get; set;}
        public string ClientName {get; set;} = string.Empty;

        public int AssetId { get; set; }
        public string Serial {get; set;} = string.Empty;

        public int AssetTypeId {get; set;}
        public string AssetTypeName {get; set;} = string.Empty;

    }

    public class WorkOrderDTO
    {
        public int Id {get; set;}
        public WorkOrderType Type {get; set;}
        public WorkOrderStatus Status {get; set;}
        public WorkOrderPriority Priority {get; set;}

        public DateTime CreationDate { get; set; } 
        public DateTime? CompletionDate { get; set; } 
    }

    public class UpdateWorkOderDTO
    {
        public WorkOrderStatus NewStatus{get; set;}
    }

    public class WorkOrderTechnicianDTO
    {
        public int TechnicianId{get; set;}

        public int WorkOrderId{get; set;}

        public bool IsLeadTechnician{get; set;}
    }
}

