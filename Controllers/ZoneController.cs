using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Data;
using TechAir_Backend_API.DTO;
using TechAir_Backend_API.Models.Entities;

namespace TechAir_Backend_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZoneController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ZoneController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Zone>>> GetZones([FromQuery] int? cityId)
        {
            IQueryable<Zone> query = _context.Zones.AsQueryable();
            if (cityId.HasValue)
            {
                query = query.Where(z => z.CityId == cityId.Value);
            }
            return await query.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Zone>> CreateZone(CreateZoneDTO dto)
        {
            if(string.IsNullOrWhiteSpace(dto.Name)) return BadRequest();

            bool cityExists = await _context.Cities.AnyAsync(c => c.Id == dto.CityId);

            if (!cityExists) return BadRequest("The specified City does not exist.");
            

            Zone zone = new()
            {
                Name = dto.Name,
                CityId = dto.CityId!.Value
            };

            _context.Zones.Add(zone);
            await _context.SaveChangesAsync();

            return Ok(zone);
        }
    }
}
