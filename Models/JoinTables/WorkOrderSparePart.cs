using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Models.Entities;

namespace TechAir_Backend_API.Models.JoinTables
{   
    [PrimaryKey(nameof(SparePartId), nameof(WorkOrderId))]
    public class WorkOrderSparePart
    {
        public int SparePartId { get; set; }
        
        [ForeignKey("SparePartId")]
        public SparePart? SparePart { get; set; }

        public int WorkOrderId { get; set; }
        
        [ForeignKey("WorkOrderId")]
        public WorkOrder? WorkOrder { get; set; }

        [Required]
        public int QuantityUsed { get; set; }
        
        public decimal UnitCost { get; set; }
    }
}