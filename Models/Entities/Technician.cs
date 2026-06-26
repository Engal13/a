using System.ComponentModel.DataAnnotations;

namespace TechAir_Backend_API.Models.Entities
{
    public enum TechnicianStatus
    {
        Busy,
        Available,
    }

    public class Technician
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public int Experience{get; set;}
        public bool TechnicianIsActive{get; set;} = true;

        public double? Latitude{get; set;}
        public double? Longitude{get; set;}
        
        public TechnicianStatus Status { get; set; } = TechnicianStatus.Available;
    }
}