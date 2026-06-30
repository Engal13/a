using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.Data;
using TechAir_Backend_API.DTO;
using TechAir_Backend_API.Extensions;
using System.Security.Cryptography.X509Certificates;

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
                .AsNoTracking()
                .Include(w => w.Asset)
                .FirstOrDefaultAsync(w => w.Id == workOrderId);

            if(workOrder == null) return NotFound($"WorkOrder {workOrderId} not found");

            Checklist? checklist = await _context.Checklists
                .AsNoTracking()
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

                ChecklistItems = checklist.ChecklistItems!.Select(item => new ChecklistItemDTO
                {
                    Id = item.Id,
                    TaskDescription = item.TaskDescription

                }).ToList()
            };

            return Ok(ChecklistDTO);
        }

        [HttpPost]
        public async Task<ActionResult<Checklist>> createChecklist(createChecklist createChecklist)
        {
            if(await _context.Checklists.AnyAsync(ch => ch.Name == createChecklist.Name))
            {
                return Conflict($"Checklist {createChecklist.Name} already exists");
            }
            if(await _context.Checklists.AnyAsync(ch => ch.AssetTypeId == createChecklist.AssetTypeId))
            {
                return Conflict($"The asset type of {createChecklist.AssetTypeId} already has a checklist, update that checklist or change the asset type");
            }

            Checklist checklist = new()
            {
                Name = createChecklist.Name,
                AssetTypeId = createChecklist.AssetTypeId,

                ChecklistItems = createChecklist.checklistItem!.Select(item => new ChecklistItem
                {
                    TaskDescription = item.TaskDescription
                }).ToList()
            };

            _context.Checklists.Add(checklist);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCheckList), new { id = checklist.Id }, checklist); 
        } 

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCheckList(UpdateChecklist updateChecklist, int id)
        {

            if(!await _context.AssetTypes.AnyAsync(at => at.Id == updateChecklist.AssetTypeId))
            {
                return NotFound($"The asset type {updateChecklist.AssetTypeId} doenst exists");
            }

            Checklist? checklist = await _context.Checklists
                        .Include(ch => ch.ChecklistItems)
                        .FirstOrDefaultAsync(ch => ch.Id == id);

            if(checklist == null)
            {
                return NotFound($"This checklist doenst exists");
            }

            checklist.Name = updateChecklist.Name;
            checklist.AssetTypeId = updateChecklist.AssetTypeId;

            List<int> updateItems = updateChecklist.ChecklistItemDTOs.Select(i => i.Id).ToList();

            List<ChecklistItem> removedItem = checklist.ChecklistItems!
            .Where(dbItem => !updateItems.Contains(dbItem.Id))
            .ToList();

            _context.ChecklistItems.RemoveRange(removedItem);

            Dictionary<int, ChecklistItem> existingItems = checklist.ChecklistItems!.ToDictionary(dbitem => dbitem.Id);

            foreach (var item in updateChecklist.ChecklistItemDTOs)
            {
                if(item.Id == 0)
                {
                    checklist.ChecklistItems!.Add(new ChecklistItem
                    {
                        TaskDescription = item.TaskDescription
                    });
                    continue;
                }
                if(existingItems.TryGetValue(item.Id, out ChecklistItem? existingItem))
                {
                    existingItem.TaskDescription = item.TaskDescription;
                }
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteChecklist(int id)
        {
            Checklist? checklist = await _context.Checklists.FindAsync(id);

            if (checklist == null)
            {
                return NotFound();
            }

            checklist.IsDeleted = true;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}/purge")]
        public async Task<IActionResult> PurgeChecklist(int id)
        {

             Checklist? checklist = await _context.Checklists
                                    .IgnoreQueryFilters()
                                    .FirstOrDefaultAsync(ch => ch.Id == id);

            if (checklist == null)
            {
                return NotFound();
            }
            if(await _context.ChecklistRecords.AnyAsync(chr => chr.ChecklistItem!.ChecklistId == id))
            {
                return Conflict($"This checklist {id} has been already used for others work orders");
            }

            _context.Remove(checklist);
            await _context.SaveChangesAsync();

            return NoContent();

        }    
    }
}