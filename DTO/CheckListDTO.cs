using System.ComponentModel.DataAnnotations;
using System.Runtime.Versioning;
using TechAir_Backend_API.Models.Entities;

namespace TechAir_Backend_API.DTO
{
    public class ChecklistDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int AssetTypeId { get; set; }
        public string AssetTypeName{get; set;} = string.Empty;

        public List<ChecklistItem>? ChecklistItems{get; set;}
    }
}