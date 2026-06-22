using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Models.Entities;

namespace TechAir_Backend_API.Models.JoinTables
{   
    public enum ItemStatus
    {
        NotCompleted = 1,
        Completed = 2
    }

    [PrimaryKey(nameof(WorkOrderId), nameof(ChecklistItemId))]
    public class ChecklistRecord
    {
        public int WorkOrderId { get; set; }
        
        [ForeignKey("WorkOrderId")]
        public WorkOrder? WorkOrder { get; set; }

        public int ChecklistItemId { get; set; }
        
        [ForeignKey("ChecklistItemId")]
        public ChecklistItem? ChecklistItem { get; set; }

        [Required]
        public ItemStatus Status { get; set; } = ItemStatus.NotCompleted;

        [MaxLength(255)]
        public string Notes { get; set; } = string.Empty;
    }
}