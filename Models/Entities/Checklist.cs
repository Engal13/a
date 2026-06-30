using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechAir_Backend_API.Models.Entities
{
    public class Checklist
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        public int AssetTypeId { get; set; }
        
        [ForeignKey("AssetTypeId")]
        public AssetType? AssetType { get; set; }

        public List<ChecklistItem>? ChecklistItems{get; set;}

        public bool IsDeleted{get; set;} = false;
    }
}