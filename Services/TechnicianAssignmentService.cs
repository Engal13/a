using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Data;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.Models.JoinTables;

namespace TechAir_Backend_API.Services
{
    public class TechnicianAssignmentService : ITechnicianAssignmentService
    {
        private readonly AppDbContext _context;

        // Inyectamos la base de datos directamente en el Chef
        public TechnicianAssignmentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<AssignmentResult> AssignBestTechnicianAsync(int workOrderId)
        {
            WorkOrder? workOrder = await _context.WorkOrders
                .Include(w => w.MaintenancePlan)
                .Include(w => w.Asset)
                    .ThenInclude(a => a!.Zone)
                .Include(w => w.WorkOrderTechnicians)
                .FirstOrDefaultAsync(w => w.Id == workOrderId);

            if (workOrder == null)
            {
                return new AssignmentResult { Success = false, Message = $"La orden {workOrderId} no existe." };
            }

            if (workOrder.Asset?.Zone == null)
            {
                return new AssignmentResult { Success = false, Message = "El equipo asociado no tiene una zona geográfica válida." };
            }

            List<Technician>? technicians = await _context.Technicians
                .Where(t => t.Status == TechnicianStatus.Available 
                         && t.Zone!.CityId == workOrder.Asset!.Zone!.CityId
                         && (int)t.Level >= workOrder.ComplexityLevel 
                         && (int)t.Level <= workOrder.ComplexityLevel + 1)
                .ToListAsync();

            if (technicians.Count == 0)
            {
                if (workOrder.Priority < WorkOrderPriority.High)
                {
                    workOrder.Priority++;
                    await _context.SaveChangesAsync();
                }
                return new AssignmentResult { Success = false, Message = "No hay técnicos disponibles con el nivel adecuado en esta ciudad. Prioridad aumentada." };
            }

            Technician? BestCandidate = technicians
                .OrderBy(t => Math.Abs((int)t.Level - workOrder.ComplexityLevel)) 
                .ThenByDescending(t => t.ZoneId == workOrder.Asset!.ZoneId)       
                .ThenBy(t => (int)t.Level)                                        
                .FirstOrDefault();

            bool hasLeadTechnician = workOrder.WorkOrderTechnicians != null && 
                                     workOrder.WorkOrderTechnicians.Any(wt => wt.IsLeadTechnician);
            
            WorkOrderTechnician assignment = new()
            {
                TechnicianId = BestCandidate!.Id,
                WorkOrderId = workOrderId,
                IsLeadTechnician = !hasLeadTechnician, 
                HoursWorked = 0,
                AssignmentDate = DateTime.UtcNow
            };

            _context.WorkOrderTechnicians.Add(assignment);
            BestCandidate.Status = TechnicianStatus.Busy;

            if (workOrder.Status == WorkOrderStatus.Pending)
            {
                workOrder.Status = WorkOrderStatus.InProgress;
            }
            
            await _context.SaveChangesAsync();

            return new AssignmentResult
            {
                Success = true,
                Message = "Técnico asignado exitosamente.",
                TechnicianId = BestCandidate.Id,
                TechnicianName = BestCandidate.Name,
                IsLead = assignment.IsLeadTechnician
            };
        }
    }
}