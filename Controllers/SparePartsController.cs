using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Data;
using TechAir_Backend_API.DTO;
using TechAir_Backend_API.Models.Entities;

namespace TechAir_Backend_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SparePartsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SparePartsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SparePartsDTO>>> GetSpareParts()
        {
            List<SparePartsDTO> spareParts = await _context.SpareParts
                .Select(sp => new SparePartsDTO
                {
                    Id = sp.Id,
                    Name = sp.Name,
                    AvailableQuantity = sp.AvailableQuantity,
                    MinimumQuantity = sp.MinimumQuantity,
                    UnitCost = sp.UnitCost
                })
                .ToListAsync();

            if (spareParts.Count == 0)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "No spare parts found",
                    Detail = "There are no spare parts registered in the inventory.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            return Ok(spareParts);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SparePartsDTO>> GetSparePart(int id)
        {
            SparePart? sparePart = await _context.SpareParts.FindAsync(id);

            if (sparePart == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Spare part not found",
                    Detail = $"Spare part with ID {id} was not found.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            SparePartsDTO sparePartDTO = new()
            {
                Id = sparePart.Id,
                Name = sparePart.Name,
                AvailableQuantity = sparePart.AvailableQuantity,
                MinimumQuantity = sparePart.MinimumQuantity,
                UnitCost = sparePart.UnitCost
            };

            return Ok(sparePartDTO);
        }

        [HttpPost]
        public async Task<ActionResult<SparePartsDTO>> CreateSparePart(CreateSparePartsDTO createDto)
        {
            SparePart newSparePart = new()
            {
                Name = createDto.Name,
                AvailableQuantity = createDto.AvailableQuantity,
                MinimumQuantity = createDto.MinimumQuantity,
                UnitCost = createDto.UnitCost
            };

            _context.SpareParts.Add(newSparePart);
            await _context.SaveChangesAsync();

            SparePartsDTO sparePartDTO = new()
            {
                Id = newSparePart.Id,
                Name = newSparePart.Name,
                AvailableQuantity = newSparePart.AvailableQuantity,
                MinimumQuantity = newSparePart.MinimumQuantity,
                UnitCost = newSparePart.UnitCost
            };

            return CreatedAtAction(nameof(GetSparePart), new { id = newSparePart.Id }, sparePartDTO);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSparePart(int id, UpdateSparePartsDTO updateDto)
        {
            SparePart? existingSparePart = await _context.SpareParts.FindAsync(id);

            if (existingSparePart == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Spare part not found",
                    Detail = $"Spare part with ID {id} was not found.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            existingSparePart.Name = updateDto.Name;
            existingSparePart.AvailableQuantity = updateDto.AvailableQuantity;
            existingSparePart.MinimumQuantity = updateDto.MinimumQuantity;
            existingSparePart.UnitCost = updateDto.UnitCost;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}/purge")]
        public async Task<IActionResult> PurgeSparePart(int id)
        {
            SparePart? sparePart = await _context.SpareParts.FindAsync(id);

            if (sparePart == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Spare part not found",
                    Detail = $"Spare part with ID {id} was not found.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            if(await _context.WorkOrderSpareParts.AnyAsync(ws => ws.SparePartId == id))
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Spare part is in use",
                    Detail = "This spare part cannot be permanently deleted because it has been used in work orders.",
                    Status = StatusCodes.Status409Conflict
                });
            }

            _context.SpareParts.Remove(sparePart);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSparePart(int id)
        {
            SparePart? sparePart = await _context.SpareParts.FirstOrDefaultAsync(s => s.Id == id && s.IsSparePartActive);

            if (sparePart == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Spare part not found",
                    Detail = $"Spare part with ID {id} was not found or is already inactive.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            sparePart.IsSparePartActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}