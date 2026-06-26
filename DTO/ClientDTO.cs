using System.ComponentModel.DataAnnotations;

namespace TechAir_Backend_API.DTO
{
    public class ClientCreateDTO
    {
        [Required(ErrorMessage ="The client's name is required")]
        [MaxLength(100)]
        public string Name{get; set;} = string.Empty;

        [EmailAddress(ErrorMessage ="The email format is invalid")]
        public string Email{get; set;} = string.Empty;
         
        [Phone(ErrorMessage = "Please provide a valid phone number.")]
        public string Phone { get; set; } = string.Empty;
        public string ServiceAddress { get; set; } = string.Empty;
    }

    public class ClientUpdateDTO
    {

        [EmailAddress(ErrorMessage ="The email format is invalid")]
        public string Email{get; set;} = string.Empty;
         
        [Phone(ErrorMessage = "Please provide a valid phone number.")]
        public string Phone{get; set;} = string.Empty;
        
        public string ServiceAddress { get; set; } = string.Empty;
    }

    public class ClientListDTO
    {
        public int Id{get; set;} 
        public string Name{get; set;} = string.Empty;
        public string Phone{get; set;} = string.Empty;

    }

    public class ClientDetailDTO
    {
        public int Id{get; set;} 
        public string Name{get; set;} = string.Empty;
        public string Email{get; set;} = string.Empty;
        public string Phone{get; set;} = string.Empty;

        public string ServiceAddress { get; set; } = string.Empty;
        public List<AssetSummaryDTO> Assets { get; set; } = new List<AssetSummaryDTO>();
        
    }

}

