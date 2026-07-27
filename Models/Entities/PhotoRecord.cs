using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechAir_Backend_API.Models.Entities
{
    public enum PhotoType
    {
        Before = 1,
        After = 2
    }

    public class PhotoRecord : AuditableEntity
    {
        [Key]
        public int Id { get; set; }

        public int WorkOrderId { get; set; }
        
        [ForeignKey("WorkOrderId")]
        public WorkOrder? WorkOrder { get; set; }

        public string Description { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty; // Mejor que "Ruta"

        public DateTime UploadDate { get; set; } = DateTime.UtcNow;
        
        public PhotoType Type { get; set; }
    }
}