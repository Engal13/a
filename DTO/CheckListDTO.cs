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
        public string AssetTypeName{get; set;} = string.Empty;

        public List<ChecklistItemDTO>? ChecklistItems{get; set;}
    }

    public class ChecklistItemDTO
    {

        public int Id{get; set;}
        public string TaskDescription {get; set;} = string.Empty;
    }
    public class CreateChecklistItemDTO
    {
        [Required]
        [MaxLength(100)]
        public string TaskDescription {get; set;} = string.Empty;
    }

     public class UpdateChecklist
    {
        [MaxLength(100)]
        public string Name {get; set;} = string.Empty;

        public int AssetTypeId{get; set;}

        public List<UpdateChecklistItemDTO> ChecklistItemDTOs{get; set;} = new();
    }

    public class UpdateChecklistItemDTO
    {

        public int Id{get; set;}
        [Required]
        [MaxLength(100)]
        public string TaskDescription {get; set;} = string.Empty;
    }

    public class createChecklist
    {
        [Required]
        [MaxLength(100)]
        public string Name{get; set;} = string.Empty;

        [Required]
        public int AssetTypeId{get; set;}


        [Required]
        public List<CreateChecklistItemDTO>? checklistItem{get; set;}
    }
}