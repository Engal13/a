using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechAir_Backend_API.Models.Entities
{
    public enum CapacityUnit
    {
        BTU = 1,
        HP = 2,
        Kw = 3,
        kWh = 4,
        Other = 5
        
    }
    public class Asset
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Serial { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Brand { get; set; } = string.Empty;
        
        public string Model { get; set; } = string.Empty;
        public int CapacityValue { get; set; }    
        public CapacityUnit CapacityUnit{get; set;} = CapacityUnit.Other;

        [Required]
        [MaxLength(255)]
        public string ExactAddress { get; set; } = string.Empty;
        public string ReferencePoint {get; set;} = string.Empty;

        public bool IsAssetActive{get; set;} = true;

        // Relaciones
        public List<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();

        [Required]
        public int ZoneId{get; set;}

        [ForeignKey("ZoneId")]
        public Zone? Zone{get; set;}

        [Required]
        public int ClientId { get; set; }
        
        [ForeignKey("ClientId")]
        public Client? Client { get; set; }

        [Required]
        public int AssetTypeId { get; set; } 

        [ForeignKey("AssetTypeId")]
        public AssetType? AssetType { get; set; }
    }
}