using System;
using System.Collections.Generic;
using TechAir_Backend_API.Models.Entities;

namespace TechAir_Backend_API.DTO
{
    public class ReportsDTO
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Resumen de Órdenes de Trabajo y Activos
        public int TotalWorkOrdersCreated { get; set; }
        public int TotalWorkOrdersCompleted { get; set; }
        public int TotalWorkOrdersCancelled { get; set; }
        public int TotalAssetsRegistered { get; set; }

        // Resumen Financiero y Operativo
        public decimal TotalRevenue { get; set; }
        public decimal TotalLaborCost { get; set; }
        public decimal TotalSparePartsCost { get; set; }
        public double TotalHoursWorked { get; set; }

        // Desgloses
        public List<ReportAssetSummaryDTO> NewlyRegisteredAssets { get; set; } = new List<ReportAssetSummaryDTO>();
        public List<WorkOrderRevenueDTO> WorkOrderRevenues { get; set; } = new List<WorkOrderRevenueDTO>();
        public List<TechnicianPerformanceDTO> TechnicianPerformances { get; set; } = new List<TechnicianPerformanceDTO>();
        public List<WorkOrderTypeSummaryDTO> WorkOrderTypeSummaries { get; set; } = new List<WorkOrderTypeSummaryDTO>();
        public List<SparePartUsageDTO> MostUsedSpareParts { get; set; } = new List<SparePartUsageDTO>();
        public List<LowStockSparePartDTO> LowStockAlerts { get; set; } = new List<LowStockSparePartDTO>();
    }

    public class LowStockSparePartDTO
    {
        public int SparePartId { get; set; }
        public string SparePartName { get; set; } = string.Empty;
        public int AvailableQuantity { get; set; }
        public int MinimumQuantity { get; set; }
    }

    public class SparePartUsageDTO
    {
        public int SparePartId { get; set; }
        public string SparePartName { get; set; } = string.Empty;
        public int TotalQuantityUsed { get; set; }
        public decimal TotalCost { get; set; }
    }

    public class ReportAssetSummaryDTO
    {
        public int Id { get; set; }
        public string Serial { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class TechnicianPerformanceDTO
    {
        public int TechnicianId { get; set; }
        public string TechnicianName { get; set; } = string.Empty;
        public int CompletedWorkOrders { get; set; }
        public double HoursWorked { get; set; }
    }

    public class WorkOrderTypeSummaryDTO
    {
        public string TypeName { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class WorkOrderRevenueDTO
    {
        public int WorkOrderId {get; set;}
        public DateTime CreatedTime {get; set;}
        public WorkOrderType WorkOrderType {get; set;}
        public decimal WorkOrderRevenue {get; set;}
    }
}
