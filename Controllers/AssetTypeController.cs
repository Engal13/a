using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.Data;
using TechAir_Backend_API.DTO;

namespace TechAir_Backend_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetTypeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AssetTypeController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AssetTypeListDTO>>> GetAssetTypes()
        {
            List<AssetTypeListDTO> types = await _context.AssetTypes
                .Select(at => new AssetTypeListDTO
                {
                    Id = at.Id,
                    Name = at.Name
                })
                .ToListAsync();

            if(types.Count == 0)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "No asset types found",
                    Detail = "There are no asset types registered in the system.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            return Ok(types);
        }

        [HttpPost]
        public async Task<ActionResult<AssetType>> CreateAssetType(CreateAssetType type)
        {
            if(await _context.AssetTypes.AnyAsync(at => at.Name == type.Name))
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Asset type already exists",
                    Detail = $"An asset type named '{type.Name}' already exists.",
                    Status = StatusCodes.Status409Conflict
                });
            }

            AssetType newType = new()
            {
                Name = type.Name
            };

            _context.AssetTypes.Add(newType);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAssetTypes), new {id = newType.Id}, newType);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteType(int id)
        {
            if(await _context.Assets.AnyAsync(a => a.AssetTypeId == id))
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Asset type is in use",
                    Detail = "This asset type cannot be deleted because it is associated with existing assets.",
                    Status = StatusCodes.Status409Conflict
                });
            }

            AssetType? assetType = await _context.AssetTypes.FindAsync(id);

            if (assetType == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Asset type not found",
                    Detail = $"Asset type with ID {id} was not found.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            _context.Remove(assetType);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}