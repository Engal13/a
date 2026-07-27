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
                .AsNoTracking()
                .Include(w => w.Asset)
                .FirstOrDefaultAsync(w => w.Id == workOrderId);

            if(workOrder == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Work order not found",
                    Detail = $"Work order with ID {workOrderId} was not found.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            Checklist? checklist = await _context.Checklists
                .AsNoTracking()
                .Include(ch => ch.ChecklistItems)
                .Include(ch => ch.AssetType)
                .FirstOrDefaultAsync(ch => ch.AssetTypeId == workOrder.Asset!.AssetTypeId);

            if(checklist == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Checklist not found",
                    Detail = "No checklist was found for the asset type associated with this work order.",
                    Status = StatusCodes.Status404NotFound
                });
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
        public async Task<ActionResult<Checklist>> createChecklist(CreateChecklist createChecklist)
        {
            if(await _context.Checklists.AnyAsync(ch => ch.Name == createChecklist.Name))
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Checklist name already exists",
                    Detail = $"A checklist named '{createChecklist.Name}' already exists.",
                    Status = StatusCodes.Status409Conflict
                });
            }

            if(await _context.Checklists.AnyAsync(ch => ch.AssetTypeId == createChecklist.AssetTypeId))
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Asset type already has a checklist",
                    Detail = $"Asset type with ID {createChecklist.AssetTypeId} already has a checklist. Update the existing checklist or choose a different asset type.",
                    Status = StatusCodes.Status409Conflict
                });
            }

            Checklist checklist = new()
            {
                Name = createChecklist.Name,
                AssetTypeId = createChecklist.AssetTypeId,

                ChecklistItems = createChecklist.ChecklistItem!.Select(item => new ChecklistItem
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
                return NotFound(new ProblemDetails
                {
                    Title = "Asset type not found",
                    Detail = $"Asset type with ID {updateChecklist.AssetTypeId} does not exist.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            Checklist? checklist = await _context.Checklists
                        .Include(ch => ch.ChecklistItems)
                        .FirstOrDefaultAsync(ch => ch.Id == id);

            if(checklist == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Checklist not found",
                    Detail = $"Checklist with ID {id} does not exist.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            checklist.Name = updateChecklist.Name;
            checklist.AssetTypeId = updateChecklist.AssetTypeId;

            if(updateChecklist.ItemIdsToDelete.Count != 0)
            {
                List<ChecklistItem> itemsToRemove = checklist.ChecklistItems!
                    .Where(dbItem => updateChecklist.ItemIdsToDelete.Contains(dbItem.Id))
                    .ToList();

                _context.ChecklistItems.RemoveRange(itemsToRemove);
            }

            if(updateChecklist.ItemsToUpdate.Count != 0)
            {
                // Obtener los items de la BD y guardarlos en el diccionario
                Dictionary<int, ChecklistItem> existingItems = checklist.ChecklistItems!.ToDictionary(i => i.Id);

                // Recorrer la lista de items a actualizar que mando el cliente
                foreach (var item in updateChecklist.ItemsToUpdate)
                {
                    if (!existingItems.TryGetValue(item.Id, out ChecklistItem? existingItem))
                    {
                        return BadRequest(new ProblemDetails
                        {
                            Title = "Item not found",
                            Detail = $"Checklist item with ID {item.Id} does not belong to this checklist.",
                            Status = StatusCodes.Status400BadRequest
                        });
                    }

                    existingItem.TaskDescription = item.TaskDescription;
                }
            }

            if(updateChecklist.ItemsToCreate.Count != 0)
            {
                // Agregar items nuevos
                foreach (var item in updateChecklist.ItemsToCreate)
                {
                    checklist.ChecklistItems!.Add(new ChecklistItem
                    {
                        TaskDescription = item.TaskDescription
                    });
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
                return NotFound(new ProblemDetails
                {
                    Title = "Checklist not found",
                    Detail = $"Checklist with ID {id} was not found.",
                    Status = StatusCodes.Status404NotFound
                });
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
                return NotFound(new ProblemDetails
                {
                    Title = "Checklist not found",
                    Detail = $"Checklist with ID {id} was not found.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            if(await _context.ChecklistRecords.AnyAsync(chr => chr.ChecklistItem!.ChecklistId == id))
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Checklist is in use",
                    Detail = $"Checklist with ID {id} cannot be permanently deleted because it has been used in work orders.",
                    Status = StatusCodes.Status409Conflict
                });
            }

            _context.Remove(checklist);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}