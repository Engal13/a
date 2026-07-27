using System.ComponentModel.DataAnnotations;
using System.Runtime.Versioning;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.Models;

namespace TechAir_Backend_API.DTO
{
    public class ChecklistDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int AssetTypeId { get; set; }
        public string AssetTypeName { get; set; } = string.Empty;

        public List<ChecklistItemDTO>? ChecklistItems { get; set; }
    }

    public class ChecklistItemDTO
    {
        public int Id { get; set; }
        public string TaskDescription { get; set; } = string.Empty;
    }

    public class CreateChecklistItemDTO
    {
        [Required(ErrorMessage = "Task description can't be empty")]
        [MaxLength(100)]
        public string TaskDescription { get; set; } = string.Empty;
    }

    public class UpdateChecklist
    {
        [Required(ErrorMessage = "Checklist name can't be empty")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "AssetTypeId must reference a valid asset type")]
        public int AssetTypeId { get; set; }

        // Items existentes a actualizar
        public List<UpdateChecklistItemDTO> ItemsToUpdate { get; set; } = new();

        // Items nuevos a agregar
        public List<CreateChecklistItemDTO> ItemsToCreate { get; set; } = new();

        // IDs de items a eliminar
        public List<int> ItemIdsToDelete { get; set; } = new();
    }

    public class UpdateChecklistItemDTO
    {
        [Required(ErrorMessage = "Item Id is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Item Id must reference an existing checklist item")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Task description can't be empty")]
        [MaxLength(100)]
        public string TaskDescription { get; set; } = string.Empty;
    }

    public class CreateChecklist
    {
        [Required(ErrorMessage = "Checklist name can't be empty")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "AssetTypeId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "AssetTypeId must reference a valid asset type")]
        public int AssetTypeId { get; set; }

        [Required(ErrorMessage = "At least one checklist item is required")]
        public List<CreateChecklistItemDTO>? ChecklistItem { get; set; }
    }
}