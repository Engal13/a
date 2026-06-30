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

            if(!types.Any()) NotFound($"Not assets types found");

            return Ok(types);
        }

        [HttpPost]
        public async Task<ActionResult<AssetType>> CreateAssetType(CreateAssetType type)
        {
            if(await _context.AssetTypes.AnyAsync(at => at.Name == type.Name)) return Conflict($"The type {type.Name} already exists" );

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
                return Conflict("AssetType is in use by existing assets.");
            }

            AssetType? assetType = await _context.AssetTypes.FindAsync(id);

            if (assetType == null)
            {
                return NotFound();
            }

            _context.Remove(assetType);

            await _context.SaveChangesAsync();

            return NoContent();


        }

    }
}