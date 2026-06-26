using System.ComponentModel.DataAnnotations;
using System.Runtime.Versioning;
using TechAir_Backend_API.Models.Entities;

namespace TechAir_Backend_API.DTO
{

    public class CreateTechnicianDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name{get; set;} = string.Empty;
        
        [Phone(ErrorMessage = "Please provide a valid phone number.")]
        public string Phone {get; set;} = string.Empty;
        
        [EmailAddress(ErrorMessage ="The email format is invalid")]
        public string Email{get; set;} = string.Empty;

        [Required]
        [Range(1,5, ErrorMessage = "Experience must be between 1 and 5")]
        public int Experience{get; set;}
    }
    public class TechnicianDTO
    {
        public int Id {get; set;}


        public int Experience{get; set;}
        public double? Latitude{get; set;}
        public double? Longitude{get; set;}

        public string Name {get; set;} = string.Empty;
        public string Email{get; set;} = string.Empty;
        public string Phone{get; set;} = string.Empty; 

        public TechnicianStatus Status{get; set;}
    }

    public class TechnicianSummaryDTO
    {
        public int Id {get; set;}
        public string Name {get; set;} = string.Empty;
        public string Email{get; set;} = string.Empty;
        public string Phone{get; set;} = string.Empty; 

        public TechnicianStatus Status{get; set;}
    }

    public class UpdateTechnicianDTO
    {   
        [Required]
        [MaxLength(100)]
        public string Name{get; set;} = string.Empty;
        [Phone(ErrorMessage = "Please provide a valid phone number.")]
        public string Phone {get; set;} = string.Empty;
        public bool TechnicianIsActive{get; set;}

        [Required]
        [Range(1,5, ErrorMessage = "Experience must be between 1 and 5")]
        public int Experience{get; set;}
        public TechnicianStatus Status {get; set;}
    }

    public class UpdateLocationDTO
    {   
        [Required]
        [Range(-90.0, 90.0, ErrorMessage = "Latitude must be between -90 and 90")]
        public double? Latitude {get; set;}

        [Required]
        [Range(-180.0, 180.0, ErrorMessage = "Longitude must be between -180 and 180")]
        public double? Longitude {get; set;}
    }
}