using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.DTO;
using TechAir_Backend_API.Data;
using System.Runtime.InteropServices;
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
            var WorkOrder = await _context.WorkOrders
                .Include(w => w.Client)
                .Include(w => w.MaintenancePlan)
                .Include(w => w.Asset)
                    .ThenInclude(a => a!.AssetType)
                .FirstOrDefaultAsync(w => w.Id == id);


            if(WorkOrder == null)
            {
                return NotFound($"WorkOrder: {id} doesn't exists");
            }

            var WorkOrderDetailDTO = new WorkOrderDetailDTO
            {
                Id = WorkOrder.Id,
                Status = WorkOrder.Status,
                Priority = WorkOrder.Priority,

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
        public async Task<ActionResult<IEnumerable<WorkOrderDTO>> GetWorkOrder()
        {
            var WorkOrder = await _context.WorkOrders.ToListAsync();
            if(!WorkOrder.Any())
            {
                NotFound("Not WorkOrder found");
            }

            return Ok(WorkOrder);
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

            var newWorkOrder = new WorkOrder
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
    }
}