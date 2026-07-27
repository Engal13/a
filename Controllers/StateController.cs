using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Data;
using TechAir_Backend_API.DTO;
using TechAir_Backend_API.Models.Entities;

namespace TechAir_Backend_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StateController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StateController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StateGetDTO>>> GetStates([FromQuery] int? countryId)
        {
            IQueryable<State> query = _context.States
                .Include(s => s.Country)
                .Include(s => s.Cities)
                .AsQueryable();
                
            if (countryId.HasValue)
            {
                query = query.Where(s => s.CountryId == countryId.Value);
            }

            var states = await query
                .Select(s => new StateGetDTO
                {
                    Id = s.Id,
                    Name = s.Name,
                    CountryId = s.CountryId,
                    Country = s.Country != null ? new CountryBaseDTO
                    {
                        Id = s.Country.Id,
                        Name = s.Country.Name
                    } : null,
                    Cities = s.Cities != null ? s.Cities.Select(c => new CityBaseDTO
                    {
                        Id = c.Id,
                        Name = c.Name,
                        StateId = c.StateId
                    }).ToList() : new List<CityBaseDTO>()
                })
                .ToListAsync();

            return Ok(states);
        }

        [HttpPost]
        public async Task<ActionResult<State>> CreateState(CreateStateDTO dto)
        {
            if(!dto.CountryId.HasValue) return BadRequest("CountryId is required.");

            if(string.IsNullOrWhiteSpace(dto.Name)) return BadRequest();

            bool countryExists = await _context.Countries.AnyAsync(c => c.Id == dto.CountryId.Value);

            if(!countryExists) return BadRequest("The specified Country does not exist.");


            State state = new()
            {
                Name = dto.Name,
                CountryId = dto.CountryId.Value
            };   

            _context.States.Add(state);
            await _context.SaveChangesAsync();

            // Cargar la relación para que se devuelva en la respuesta
            await _context.Entry(state).Reference(s => s.Country).LoadAsync();

            return Ok(state);
        }
    }
}
