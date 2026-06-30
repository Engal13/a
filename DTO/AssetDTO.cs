using System.ComponentModel.DataAnnotations;
using System.Runtime.Versioning;
using TechAir_Backend_API.Models.Entities;

namespace TechAir_Backend_API.DTO
{
    public class CreateAssetDTO
    {

        [Required(ErrorMessage = "Serial can't be empty")]
        [MaxLength(100)]
        public string Serial { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int CapacityValue { get; set; }    
        public CapacityUnit CapacityUnit { get; set; } = CapacityUnit.Other;
        public int ZoneId{get; set;}
        public string ZoneName{get; set;} = string.Empty;
        public string ExactAddress { get; set; } = string.Empty;
        public string ReferencePoint {get; set;} = string.Empty;

        [Required(ErrorMessage = "The asset has to be linked to a client")]
        public int ClientId{get; set;}

        [Required(ErrorMessage ="The asset has to have a type")]
        public int AssetTypeId{get; set;}
    }

    public class UpdateAssetDTO
    {
        [Required]
        [MaxLength(100)]
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int CapacityValue { get; set; }    
        public CapacityUnit CapacityUnit { get; set; } = CapacityUnit.Other;

        public int ZoneId{get; set;}
        public string ZoneName{get; set;} = string.Empty;
        public string ExactAddress { get; set; } = string.Empty;
        public string ReferencePoint {get; set;} = string.Empty;

    }

    // Un resumen de los equipos que le pertenecen al cliente
    public class AssetSummaryDTO
    {
        public int Id { get; set; }
        public string Model { get; set; } = string.Empty; 
        public string Serial { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
    }

    public class AssetsDetailDTO
    {
        public int Id {get; set;}
        public string Serial { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int CapacityValue { get; set; }    
        public CapacityUnit CapacityUnit { get; set; } = CapacityUnit.Other;
        public int ClientId{get; set;}
        public string ClientName{get; set;} = string.Empty;
        public int AssetTypeId{get; set;}
        public string AssetTypeName {get; set;} = string.Empty;


        public int ZoneId{get; set;}
        public string ZoneName{get; set;} = string.Empty;
        public string ExactAddress { get; set; } = string.Empty;
        public string ReferencePoint {get; set;} = string.Empty;

    }

    public class AssetTypeListDTO
    {
        public int Id {get; set;}
        public string Name{get; set;} = string.Empty;
    }

    public class CreateAssetType
    {
        public string Name {get; set;} = string.Empty;
    }
    
}