using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Data;
using TechAir_Backend_API.DTO;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.Models.JoinTables;

namespace TechAir_Backend_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<ReportsDTO>> GetReport([FromQuery] DateTime startDate, [FromQuery] DateTime endDate, [FromQuery] int limit = 5)
        {
            if (startDate > endDate)
            {
                return BadRequest(new ProblemDetails 
                { 
                    Title = "Validation Error", 
                    Detail = "StartDate must be before EndDate.",
                    Status = 400
                });
            }

            ReportsDTO report = new() 
            {
                StartDate = startDate,
                EndDate = endDate
            };

            // 1. Órdenes de Trabajo (creadas en el rango)
            List<WorkOrder> workOrders = await _context.WorkOrders
                .Where(w => w.CreatedAt >= startDate && w.CreatedAt <= endDate)
                .ToListAsync();

            report.TotalWorkOrdersCreated = workOrders.Count;
            report.TotalWorkOrdersCompleted = workOrders.Count(w => w.Status == WorkOrderStatus.Completed);
            report.TotalWorkOrdersCancelled = workOrders.Count(w => w.Status == WorkOrderStatus.Cancelled);

            // 2. Activos Registrados
            report.TotalAssetsRegistered = await _context.Assets
                .CountAsync(a => a.CreatedAt >= startDate && a.CreatedAt <= endDate);

            report.NewlyRegisteredAssets = await _context.Assets
                .Where(a => a.CreatedAt >= startDate && a.CreatedAt <= endDate)
                .OrderByDescending(a => a.CreatedAt)
                .Take(limit)
                .Select(a => new ReportAssetSummaryDTO
                {
                    Id = a.Id,
                    Serial = a.Serial,
                    Brand = a.Brand,
                    Model = a.Model,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            // 3. Resumen Financiero y Repuestos 
            var workOrderIds = workOrders.Select(w => w.Id).ToList();

            var sparePartsUsed = await _context.WorkOrderSpareParts
                .Include(w => w.SparePart)
                .Where(w => workOrderIds.Contains(w.WorkOrderId))
                .ToListAsync();

            report.TotalSparePartsCost = sparePartsUsed.Sum(s => s.QuantityUsed * s.UnitCost);

            var techniciansWorked = await _context.WorkOrderTechnicians
                .Include(w => w.Technician)
                .Where(w => workOrderIds.Contains(w.WorkOrderId))
                .ToListAsync();

            report.TotalLaborCost = techniciansWorked.Sum(t => t.HoursWorked * (t.Technician != null ? t.Technician.HourlyRate : 0));
            report.TotalHoursWorked = techniciansWorked.Sum(t => t.HoursWorked);

            report.TotalRevenue = report.TotalLaborCost + report.TotalSparePartsCost;

            // 4. Desgloses: Repuestos más usados (Top N)
            report.MostUsedSpareParts = sparePartsUsed
                .GroupBy(s => new { s.SparePartId, s.SparePart!.Name })
                .Select(g => new SparePartUsageDTO
                {
                    SparePartId = g.Key.SparePartId,
                    SparePartName = g.Key.Name,
                    TotalQuantityUsed = g.Sum(x => x.QuantityUsed),
                    TotalCost = g.Sum(x => x.QuantityUsed * x.UnitCost)
                })
                .OrderByDescending(s => s.TotalQuantityUsed)
                .Take(limit)
                .ToList();

            // 5. Desgloses: Rendimiento por técnico (Top N)
            report.TechnicianPerformances = techniciansWorked
                .GroupBy(t => new { t.TechnicianId, t.Technician!.Name })
                .Select(g => new TechnicianPerformanceDTO
                {
                    TechnicianId = g.Key.TechnicianId,
                    TechnicianName = g.Key.Name,
                    CompletedWorkOrders = g.Select(w => w.WorkOrderId).Distinct().Count(), // Órdenes en las que participó
                    HoursWorked = g.Sum(x => x.HoursWorked)
                })
                .OrderByDescending(t => t.HoursWorked)
                .Take(limit)
                .ToList();

            // 6. Desgloses: Tipo de Ordenes
            report.WorkOrderTypeSummaries = workOrders
                .GroupBy(w => w.Type)
                .Select(g => new WorkOrderTypeSummaryDTO
                {
                    TypeName = g.Key.ToString(),
                    Count = g.Count()
                })
                .Take(limit)
                .ToList();

            // 7. Desglose: WorkOrder Revenues (Top N más caras/recientes)
            report.WorkOrderRevenues = workOrders
                .Select(w => new WorkOrderRevenueDTO
                {
                    WorkOrderId = w.Id,
                    CreatedTime = w.CreatedAt,
                    WorkOrderType = w.Type,
                    WorkOrderRevenue = sparePartsUsed.Where(s => s.WorkOrderId == w.Id).Sum(s => s.QuantityUsed * s.UnitCost) 
                                     + techniciansWorked.Where(t => t.WorkOrderId == w.Id).Sum(t => t.HoursWorked * (t.Technician != null ? t.Technician.HourlyRate : 0))
                })
                .OrderByDescending(w => w.WorkOrderRevenue)
                .Take(limit)
                .ToList();

            // 8. Low Stock Alerts (Top N más críticos)
            report.LowStockAlerts = await _context.SpareParts
                .Where(s => s.AvailableQuantity <= s.MinimumQuantity)
                .OrderBy(s => s.AvailableQuantity)
                .Take(limit)
                .Select(s => new LowStockSparePartDTO
                {
                    SparePartId = s.Id,
                    SparePartName = s.Name,
                    AvailableQuantity = s.AvailableQuantity,
                    MinimumQuantity = s.MinimumQuantity
                })
                .Take(limit)
                .ToListAsync();

            return Ok(report);
        }
    }
}
