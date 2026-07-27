using System.ComponentModel.DataAnnotations;

namespace TechAir_Backend_API.Models.Entities
{
    public class AssetType
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
    }
}