using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Data;
using TechAir_Backend_API.DTO;
using TechAir_Backend_API.Models.Entities;

namespace TechAir_Backend_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CityController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<City>>> GetCities([FromQuery] int? stateId)
        {
            IQueryable<City> query = _context.Cities.AsQueryable();
            if (stateId.HasValue)
            {
                query = query.Where(c => c.StateId == stateId.Value);
            }
            return await query.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<City>> CreateCity(CreateCityDTO dto)
        {
            bool stateExists = await _context.States.AnyAsync(s => s.Id == dto.StateId);

            if(string.IsNullOrWhiteSpace(dto.Name)) return BadRequest();
            
            if (!stateExists) return BadRequest("The specified State does not exist.");

            City city = new()
            {
                Name = dto.Name,
                StateId = dto.StateId!.Value
            };

            _context.Cities.Add(city);
            await _context.SaveChangesAsync();

            return Ok(city);
        }
    }
}
