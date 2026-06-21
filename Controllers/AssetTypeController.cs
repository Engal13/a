using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.Data;
using TechAir_Backend_API.DTO; // Asumiendo que crearás un AssetTypeListDTO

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
            var types = await _context.AssetTypes
                .Select(at => new AssetTypeListDTO 
                { 
                    Id = at.Id, 
                    Name = at.Name 
                })
                .ToListAsync();

            return Ok(types);
        }
    }
}