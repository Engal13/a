                                                using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.DTO;
using TechAir_Backend_API.Data;
using TechAir_Backend_API.Extensions;
using TechAir_Backend_API.Models.JoinTables;

namespace TechAir_Backend_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkOrderController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WorkOrderController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<WorkOrderDetailDTO>> GetWorkOrderDetail(int id)
        {
            WorkOrder? WorkOrder = await _context.WorkOrders
                .Include(w => w.Client)
                .Include(w => w.MaintenancePlan)
                .Include(w => w.Asset)
                    .ThenInclude(a => a!.AssetType)
                .FirstOrDefaultAsync(w => w.Id == id);


            if (WorkOrder == null)
            {
                return NotFound($"Work Order: {id} doesn't exists");
            }

            WorkOrderDetailDTO WorkOrderDetailDTO = new()
            {
                Id = WorkOrder.Id,
                Status = WorkOrder.Status,
                Priority = WorkOrder.Priority,
                Description = WorkOrder.Description,
                Type = WorkOrder.Type,

                AssetId = WorkOrder.AssetId,
                Serial = WorkOrder.Asset!.Serial,
                AssetTypeId = WorkOrder.Asset.AssetTypeId,
                AssetTypeName = WorkOrder.Asset.AssetType!.Name,

                ZoneId = WorkOrder.Asset.ZoneId,
                ZoneName = WorkOrder.Asset.Zone!.Name + WorkOrder.Asset.Zone.City,
                ExactAddress = WorkOrder.Asset.ExactAddress,
                ReferencePoint = WorkOrder.Asset.ReferencePoint,

                ClientId = WorkOrder.ClientId,
                ClientName = WorkOrder.Client!.Name,

                MaintenancePlanId = WorkOrder.MaintenancePlanId,
                MaintenancePlanName = WorkOrder.MaintenancePlan?.MaintenancePlanName ?? "Correctivo / No plan",

                CreationDate = WorkOrder.CreationDate,
                CompletionDate = WorkOrder.CompletionDate
            };

            return Ok(WorkOrderDetailDTO);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkOrderDTO>>> GetWorkOrder()
        {
            List<WorkOrderDTO> WorkOrder = await _context.WorkOrders
                .OrderByDescending(w => w.Priority)
                .ThenBy(w => w.CreationDate)
                .Select(w => new WorkOrderDTO
                {
                    Id = w.Id,
                    Status = w.Status,
                    Priority = w.Priority,
                    CreationDate = w.CreationDate,
                    CompletionDate = w.CompletionDate
                }).ToListAsync();

            if (!WorkOrder.Any())
            {
                return NotFound($"Not Work Orders found");
            }

            return Ok(WorkOrder);
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<WorkOrderDTO>>> SearchWorkOrder(
            [FromQuery] int? id,
            [FromQuery] string? AssetName,
            [FromQuery] string? ClientName)
        {
            IQueryable<WorkOrder> query = _context.WorkOrders.AsQueryable();

            if (id.HasValue)
            {
                query = query.Where(w => w.Id == id);
            }

            if (!string.IsNullOrWhiteSpace(ClientName))
            {
                query = query.Where(w => w.Client!.Name.Contains(ClientName));
            }

            if (!string.IsNullOrWhiteSpace(AssetName))
            {
                query = query.Where(w => w.Asset!.AssetType!.Name.Contains(AssetName) || w.Asset.Serial.Contains(AssetName));
            }

            List<WorkOrderDTO> WorkOrderDTO = await query.Select(w => new WorkOrderDTO
            {
                Id = w.Id,
                Status = w.Status,
                Priority = w.Priority,
                CreationDate = w.CreationDate,
                CompletionDate = w.CompletionDate

            }).ToListAsync();

            if (!WorkOrderDTO.Any())
            {
                return NotFound("No work orders found matching the search criteria.");
            }

            return Ok(WorkOrderDTO);
        }

        [HttpPost]
        public async Task<ActionResult<WorkOrder>> CreateWorkOrder(CreateWorkOrderDTO workOrderDTO)
        {

            if (!await _context.Clients.IsActiveAndExistsAsync(workOrderDTO.ClientId))
            {
                return BadRequest("The client doenst exits or is inactive");
            }

            if (!await _context.Assets.BelongsToClientAsync(workOrderDTO.AssetId, workOrderDTO.ClientId))
            {
                return BadRequest($"Asset: {workOrderDTO.AssetId} doenst dont belong to the client{workOrderDTO.ClientId}");
            }
            if (workOrderDTO.MaintenancePlanId.HasValue && !await _context.MaintenancePlans.IsActiveAndBelongsToAssetAsync(workOrderDTO.MaintenancePlanId.Value, workOrderDTO.AssetId))
            {
                return BadRequest($"The Maintenance Plan {workOrderDTO.MaintenancePlanId} does not exist, is inactive, or belongs to a different Asset.");
            }

            WorkOrder newWorkOrder = new()
            {
                Description = workOrderDTO.Description,
                Type = workOrderDTO.Type,
                Priority = workOrderDTO.Priority,
                MaintenancePlanId = workOrderDTO.MaintenancePlanId,
                ClientId = workOrderDTO.ClientId,
                AssetId = workOrderDTO.AssetId,

            };


            _context.WorkOrders.Add(newWorkOrder);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetWorkOrderDetail), new { id = newWorkOrder.Id }, newWorkOrder);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, UpdateWorkOderDTO updateWorkOderDTO)
        {
            WorkOrder? WorkOrder = await _context.WorkOrders.FindAsync(id);

            if (WorkOrder == null)
            {
                return NotFound($"Work Order: {id} doesn't exists");
            }

            WorkOrder.Status = updateWorkOderDTO.NewStatus;

            if (WorkOrder.Status == WorkOrderStatus.Completed)
            {
                WorkOrder.CompletionDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPatch("{id}/cancel")]
        public async Task<IActionResult> CancelledWorkOrder(int id)
        {
            WorkOrder? workOrder = await _context.WorkOrders
                                    .Include(w => w.WorkOrderTechnicians!)
                                        .ThenInclude(wt => wt.Technician)
                                    .FirstOrDefaultAsync(w => w.Id == id);

            if (workOrder == null) return NotFound($"Work order with ID {id} not found.");

            workOrder.Status = WorkOrderStatus.Cancelled;

            foreach (var relation in workOrder.WorkOrderTechnicians!)
            {
                if (relation.Technician != null)
                {

                    relation.Technician.Status = TechnicianStatus.Available;
                }
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("{workorder_id}/assign")]
        public async Task<IActionResult> AssignTechnician(int workorder_id)
        {
            WorkOrder? workOrder = await _context.WorkOrders
                                .Include(w => w.MaintenancePlan)
                                .Include(w => w.Asset)
                                    .ThenInclude(a => a!.Zone)
                                .Include(w => w.WorkOrderTechnicians)
                                .FirstOrDefaultAsync(w => w.Id == workorder_id);

            if(workOrder == null)
            
            {
                return NotFound($"Work order {workorder_id} not found");
            }

            if (workOrder.Asset?.Zone == null)
            {
                return BadRequest("The team associated with this order does not have a valid geographic area assigned to it.");
            }

            List<Technician>? technicians = await _context.Technicians
                                            .Where(t => t.Status == TechnicianStatus.Available && t.Zone!.CityId == workOrder.Asset!.Zone!.CityId && 
                                            (int)t.Level >= workOrder.ComplexityLevel && (int)t.Level <= workOrder.ComplexityLevel + 1)
                                            .ToListAsync();

            if (!technicians.Any())
            {
                if(workOrder.Priority < WorkOrderPriority.High)
                {
                    workOrder.Priority++;
                    await _context.SaveChangesAsync();
                }
                
                return NotFound("There are currently no technicians available in this city to fulfill the order.");
            }

            Technician? BestCandidate = technicians.OrderBy(t => Math.Abs((int)t.Level - workOrder.ComplexityLevel)).
                                                            ThenByDescending(t => t.ZoneId == workOrder.Asset!.ZoneId)
                                                            .ThenBy(t => (int)t.Level) 
                                                            .FirstOrDefault();

            bool hasLeadTechnician = workOrder.WorkOrderTechnicians != null && 
                             workOrder.WorkOrderTechnicians.Any(wt => wt.IsLeadTechnician);
            WorkOrderTechnician assignment = new()
            {
                TechnicianId = BestCandidate!.Id,
                WorkOrderId = workorder_id,
                IsLeadTechnician = !hasLeadTechnician, 
                HoursWorked = 0,
                AssignmentDate = DateTime.UtcNow
            };

            _context.WorkOrderTechnicians.Add(assignment);

            BestCandidate.Status = TechnicianStatus.Busy;

            if(workOrder.Status == WorkOrderStatus.Pending)
            {
                workOrder.Status = WorkOrderStatus.InProgress;
            }
            
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Técnico asignado exitosamente.",
                TechnicianId = BestCandidate.Id,
                TechnicianName = BestCandidate.Name,
                IsLead = assignment.IsLeadTechnician
            });

        }
    }       
}