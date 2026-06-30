using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Models.Entities;

namespace TechAir_Backend_API.Models.JoinTables
{
    [PrimaryKey(nameof(TechnicianId), nameof(WorkOrderId))]
    public class WorkOrderTechnician
    {
        public int TechnicianId { get; set; }

        [ForeignKey("TechnicianId")]
        public Technician? Technician { get; set; }
        
        public int WorkOrderId { get; set; }

        [ForeignKey("WorkOrderId")]
        public WorkOrder? WorkOrder { get; set; }

        [Required]
        [Range(0, 1000, ErrorMessage = "Hours worked must be greater than 0")]
        public int HoursWorked { get; set; }
        
        public DateTime? AssignmentDate { get; set; } = DateTime.UtcNow;

        public bool IsLeadTechnician { get; set; }
    }
}