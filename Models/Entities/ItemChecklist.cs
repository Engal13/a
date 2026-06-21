using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechAir_Backend_API.Models.Entities
{
    public class ChecklistItem
    {
        [Key]
        public int Id { get; set; }

        public int ChecklistId { get; set; }
        
        [ForeignKey("ChecklistId")]
        public Checklist? Checklist { get; set; }

        [Required]
        [MaxLength(255)]
        public string TaskDescription { get; set; } = string.Empty;
    }
}