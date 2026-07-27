using System.ComponentModel.DataAnnotations;
using TechAir_Backend_API.Models.Entities;

namespace TechAir_Backend_API.DTO
{
    public class CreateTechnicianDTO
    {
        [Required(ErrorMessage = "Technician name can't be empty")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Please provide a valid phone number.")]
        [MaxLength(30)]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "The email format is invalid")]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Technician level is required")]
        public TechnicianLevel Level { get; set; }
    }

    public class TechnicianDTO
    {
        public int Id { get; set; }
        public TechnicianLevel Level { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public TechnicianStatus Status { get; set; }
    }

    public class TechnicianSummaryDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public TechnicianStatus Status { get; set; }
    }

    public class UpdateTechnicianDTO
    {
        [Required(ErrorMessage = "Technician name can't be empty")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Please provide a valid phone number.")]
        [MaxLength(30)]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "The email format is invalid")]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        public bool TechnicianIsActive { get; set; }

        [Required(ErrorMessage = "Technician level is required")]
        public TechnicianLevel Level { get; set; }

        public TechnicianStatus Status { get; set; }
    }
}