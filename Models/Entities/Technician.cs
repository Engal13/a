using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechAir_Backend_API.Models.Entities
{
    public enum TechnicianStatus
    {
        Busy,
        Available,
    }

    public enum TechnicianLevel
    {
        Junior = 1,
        Mid = 2,
        Senior = 3,
        Master = 4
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

        public bool TechnicianIsActive{get; set;} = true;

        [Required]
        public TechnicianLevel Level {get; set;}

        [Required]
        public int ZoneId{get; set;}

        [ForeignKey("ZoneId")]
        public Zone? Zone{get; set;}

        
        public TechnicianStatus Status { get; set; } = TechnicianStatus.Available;
    }
}