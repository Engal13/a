using System.ComponentModel.DataAnnotations;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.Models.JoinTables;
using Microsoft.AspNetCore.Http;

namespace TechAir_Backend_API.DTO
{
    public class CreateWorkOrderDTO
    {
        [Required(ErrorMessage = "Description can't be empty")]
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;
        
        public WorkOrderType Type { get; set; }

        public WorkOrderPriority Priority { get; set; } = WorkOrderPriority.Medium;
        public WorkOrderStatus Status { get; set; } = WorkOrderStatus.Pending;

        public DateTime CreationDate { get; set; } = DateTime.UtcNow;
        public DateTime? CompletionDate { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "MaintenancePlanId must reference a valid maintenance plan")]
        public int? MaintenancePlanId { get; set; }

        [Required(ErrorMessage = "ClientId is required")]
        public int? ClientId { get; set; }

        [Required(ErrorMessage = "AssetId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "AssetId must reference a valid asset")]
        public int AssetId { get; set; }

        [Required(ErrorMessage = "Complexity level is required")]
        [Range(1, 4, ErrorMessage = "Complexity level must be between 1 and 4")]
        public int ComplexityLevel { get; set; }
    }

    public class WorkOrderDetailDTO
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public WorkOrderType Type { get; set; }
        public WorkOrderStatus Status { get; set; }
        public WorkOrderPriority Priority { get; set; }

        public DateTime CreationDate { get; set; }
        public DateTime? CompletionDate { get; set; }

        public int ZoneId { get; set; }
        public string ZoneName { get; set; } = string.Empty;
        public string ExactAddress { get; set; } = string.Empty;
        public string ReferencePoint { get; set; } = string.Empty;

        public int? MaintenancePlanId { get; set; }
        public string? MaintenancePlanName { get; set; }

        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;

        public int AssetId { get; set; }
        public string Serial { get; set; } = string.Empty;

        public int AssetTypeId { get; set; }
        public string AssetTypeName { get; set; } = string.Empty;
    }

    public class WorkOrderDTO
    {
        public int Id { get; set; }
        public WorkOrderType Type { get; set; }
        public WorkOrderStatus Status { get; set; }
        public WorkOrderPriority Priority { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime? CompletionDate { get; set; }
    }

    public class UpdateWorkOderDTO
    {
        [Required(ErrorMessage = "New status is required")]
        public WorkOrderStatus NewStatus { get; set; }
    }

     public class UpdateWorkOderTechDTO
    {
        public Dictionary<int, int> TechniciasToEdit {get; set;} = new();
    }

    public class UploadPhotoDTO
    {
        [Required(ErrorMessage = "File is required")]
        public IFormFile File { get; set; } = null!;

        [Required(ErrorMessage = "Description is required")]
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Photo type is required")]
        public PhotoType Type { get; set; }
    }

    public class UpdateChecklistRecordDTO
    {
        public List<ChecklistItemRecordDTO> Items { get; set; } = new();
    }

    public class ChecklistItemRecordDTO
    {
        public int ChecklistItemId { get; set; }
        
        [Required]
        public ItemStatus Status { get; set; }
        
        public string Notes { get; set; } = string.Empty;
    }

}
