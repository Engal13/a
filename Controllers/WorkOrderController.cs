using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.DTO;
using TechAir_Backend_API.Data;
using TechAir_Backend_API.Extensions;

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


            if(WorkOrder == null)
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
                PhysicalLocation = WorkOrder.Asset.PhysicalLocation,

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
                .Select(w => new WorkOrderDTO
                {
                    Id = w.Id,
                    Status = w.Status,
                    Priority = w.Priority,
                    CreationDate = w.CreationDate,
                    CompletionDate = w.CompletionDate
                }).ToListAsync();

            if(!WorkOrder.Any())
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

            if(id.HasValue)
            {
                query = query.Where(w => w.Id == id);
            }

            if(!string.IsNullOrWhiteSpace(ClientName))
            {
                query = query.Where(w => w.Client!.Name.Contains(ClientName));
            }

            if(!string.IsNullOrWhiteSpace(AssetName))
            {
                query = query.Where(w => w.Asset!.AssetType!.Name.Contains(AssetName) ||  w.Asset.Serial.Contains(AssetName));
            }

            List<WorkOrderDTO> WorkOrderDTO = await query.Select(w => new WorkOrderDTO
            {
                Id = w.Id,
                Status = w.Status,
                Priority = w.Priority,
                CreationDate = w.CreationDate,
                CompletionDate = w.CompletionDate

            }).ToListAsync();

            if(!WorkOrderDTO.Any())
            {
                return NotFound("No work orders found matching the search criteria.");
            }

            return Ok(WorkOrderDTO);
        }
        
        [HttpPost]
        public async Task<ActionResult<WorkOrder>> CreateWorkOrder(CreateWorkOrderDTO workOrderDTO)
        {

            if(!await _context.Clients.IsActiveAndExistsAsync(workOrderDTO.ClientId))
            {
                return BadRequest("The client doenst exits or is inactive");
            }

            if(!await _context.Assets.BelongsToClientAsync(workOrderDTO.AssetId, workOrderDTO.ClientId))
            {
                return BadRequest($"Asset: {workOrderDTO.AssetId} doenst dont belong to the client{workOrderDTO.ClientId}");
            }
            if(workOrderDTO.MaintenancePlanId.HasValue && !await _context.MaintenancePlans.IsActiveAndBelongsToAssetAsync(workOrderDTO.MaintenancePlanId.Value, workOrderDTO.AssetId))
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

            return CreatedAtAction(nameof(GetWorkOrderDetail), new {id = newWorkOrder.Id}, newWorkOrder);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, UpdateWorkOderDTO updateWorkOderDTO)
        {
            WorkOrder? WorkOrder = await _context.WorkOrders.FindAsync(id);

            if(WorkOrder == null)
            {
                return NotFound($"Work Order: {id} doesn't exists");
            }

            WorkOrder.Status = updateWorkOderDTO.NewStatus;

            if(WorkOrder.Status == WorkOrderStatus.Completed)
            {
                WorkOrder.CompletionDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}