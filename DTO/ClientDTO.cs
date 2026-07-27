using System.ComponentModel.DataAnnotations;

namespace TechAir_Backend_API.DTO
{
    public class ClientCreateDTO
    {
        [Required(ErrorMessage = "The client's name is required")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "The email format is invalid")]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Please provide a valid phone number.")]
        [MaxLength(30)]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(200)]
        public string BillingAddress { get; set; } = string.Empty;
    }

    public class ClientUpdateDTO
    {
        [EmailAddress(ErrorMessage = "The email format is invalid")]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Please provide a valid phone number.")]
        [MaxLength(30)]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(200)]
        public string BillingAddress { get; set; } = string.Empty;
    }

    public class ClientListDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
    }

    public class ClientDetailDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string BillingAddress { get; set; } = string.Empty;
        public List<AssetSummaryDTO> Assets { get; set; } = new List<AssetSummaryDTO>();
    }
}
