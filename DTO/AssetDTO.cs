using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Versioning;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.Models.JoinTables;

namespace TechAir_Backend_API.DTO
{
    public class CreateAssetDTO
    {

        [Required(ErrorMessage = "Serial can't be empty")]
        [MaxLength(100)]
        public string Serial { get; set; } = string.Empty;

        [Required(ErrorMessage = "Brand can't be empty")]
        [MaxLength(100)]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Model can't be empty")]
        [MaxLength(100)]
        public string Model { get; set; } = string.Empty;

        [Required(ErrorMessage = "ExactAdress can't be empty")]
        [MaxLength(100)]
        public string ExactAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "ReferencePoint can't be empty")]
        [MaxLength(100)]
        public string ReferencePoint {get; set;} = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Needs to be greater than 0")]
        public int CapacityValue { get; set; }    

        public CapacityUnit CapacityUnit { get; set; } = CapacityUnit.Other;

        [Range(1, int.MaxValue, ErrorMessage = "ZoneId must reference a valid zone")]
        public int ZoneId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "ClientId must reference a valid client")]
        public int ClientId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "AssetTypeId must reference a valid asset type")]
        public int AssetTypeId { get; set; }
    }

    public class UpdateAssetDTO
    {
        [Required(ErrorMessage = "Brand can't be empty")]
        [MaxLength(100)]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Model can't be empty")]
        [MaxLength(100)]
        public string Model { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Capacity needs to be greater than 0")]
        public int CapacityValue { get; set; }    

        public CapacityUnit CapacityUnit { get; set; } = CapacityUnit.Other;

        [Range(1, int.MaxValue, ErrorMessage = "ZoneId must reference a valid zone")]
        public int ZoneId { get; set; }

        [Required(ErrorMessage = "ExactAddress can't be empty")]
        [MaxLength(100)]
        public string ExactAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "ReferencePoint can't be empty")]
        [MaxLength(100)]
        public string ReferencePoint { get; set; } = string.Empty;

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
        [Required(ErrorMessage = "Asset type name can't be empty")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
    }

    public class AssetHistorialDTO
    {
        public int Id {get; set;}
        public List<WorkOrderHistorialDTO>? WorkOrderHistorials {get; set;}
    }

    public class WorkOrderHistorialDTO
    {
        public int Id {get; set;}
        public DateTime CompletedAt { get; set; }
        
        public decimal TotalCost { get; set; }
        
        public List<TechniciansHistoryDTO> TechniciansHistories {get; set;} = new();
        public List<UsedPartsDTO> UsedParts {get; set;} = new();
        public List<PhotoHistoryDTO> PhotoHistories {get; set;} = new();

        public List<ChecklistRecordHistoryDTO> ChecklistRecordHistories{get; set;} = new();
    }

    public class TechniciansHistoryDTO
    {
        public int TechnicianId { get; set; }

        public string TechnicianName {get; set;} = string.Empty;

        public int HoursWorked {get; set;}
    }

    public class UsedPartsDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal UnitCost { get; set; }
        public int Quantity {get; set;}

        public decimal Total => Quantity * UnitCost;
    }
    
    public class PhotoHistoryDTO
    {
        public int PhotoId {get; set;}
        public string PhotoURL { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public PhotoType Type { get; set; }
    }

      public class ChecklistRecordHistoryDTO
    {
        public int ChecklistRecordId { get; set; }
        public string ItemName { get; set; } = string.Empty; 
        public ItemStatus Status { get; set; }
        public string Notes { get; set; } = string.Empty; 
    }
}