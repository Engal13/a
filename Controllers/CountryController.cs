using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Data;
using TechAir_Backend_API.DTO;
using TechAir_Backend_API.Models.Entities;

namespace TechAir_Backend_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CountryController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CountryBaseDTO>> GetCountries(int id)
        {
            var countries = await _context.Countries 
                            .AsNoTracking()
                            .Include(s => s.States)
                            .FirstOrDefaultAsync(c => c.Id == id);
            
            if(countries == null) return NotFound();

            CountryBaseDTO country = new()
            {
                Id = countries.Id,
                Name = countries.Name,

                State = countries.States!.Select(states => new StatesList
                {
                    Name = states.Name
                }).ToList()
            };

            return Ok(country);
        }

        [HttpPost]
        public async Task<ActionResult<Country>> CreateCountry(CreateCountryDTO dto)
        {
            if(string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest();
            }
            
            if(await _context.Countries.AnyAsync(c => c.Name == dto.Name))
            {
                return Conflict();
            }

            Country country = new()
            {
                Name = dto.Name
            };

            _context.Countries.Add(country);
            await _context.SaveChangesAsync();

            return Ok(country);
        }
    }
}
