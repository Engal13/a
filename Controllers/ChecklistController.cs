using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.Data;
using TechAir_Backend_API.DTO;
using TechAir_Backend_API.Extensions;

namespace TechAir_Backend_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CheckListController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CheckListController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{workOrderId}")]
        public async Task<ActionResult<ChecklistDTO>> GetCheckList(int workOrderId)
        {
            WorkOrder? workOrder = await _context.WorkOrders
                .Include(w => w.Asset)
                .FirstOrDefaultAsync(w => w.Id == workOrderId);

            if(workOrder == null) return NotFound($"WorkOrder {workOrderId} not found");

            Checklist? checklist = await _context.Checklists
                .Include(ch => ch.ChecklistItems)
                .FirstOrDefaultAsync(ch => ch.AssetTypeId == workOrder.Asset!.AssetTypeId);

            if(checklist == null)
            {
                return NotFound("Not checklist found for this asset");
            }  

            ChecklistDTO ChecklistDTO = new()
            {
                Id = checklist.Id,
                Name = checklist.Name,
                AssetTypeId = checklist.AssetTypeId,
                AssetTypeName = checklist.AssetType!.Name,

                ChecklistItems = checklist.ChecklistItems
            };

            return Ok(ChecklistDTO);
        }

    }
}