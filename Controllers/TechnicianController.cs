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
    public class TechnicianController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TechnicianController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<Technician>> CreateTechnician(CreateTechnicianDTO techDTO)
        {
            if (await _context.Technicians.AnyAsync(t => t.Email == techDTO.Email))
            {
                return Conflict("This email adress is already in use");
            }

            Technician newTechnician = new()
            {
                Name = techDTO.Name,
                Email = techDTO.Email,
                Phone = techDTO.Phone,
                Experience = techDTO.Experience
            };

            _context.Technicians.Add(newTechnician);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTechnicianDetails), new { id = newTechnician.Id }, newTechnician);
        }

        [HttpGet("{id}")]

        public async Task<ActionResult<TechnicianDTO>> GetTechnicianDetails(int id)
        {
            Technician? technician = await _context.Technicians
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id && t.TechnicianIsActive);

            if (technician == null)
            {
                return NotFound("Technician not found");
            }

            TechnicianDTO techDTO = new()
            {
                Id = technician.Id,
                Name = technician.Name,
                Email = technician.Email,
                Phone = technician.Phone,
                Experience = technician.Experience,
                Status = technician.Status,
                Latitude = technician.Latitude,
                Longitude = technician.Longitude

            };

            return Ok(techDTO);
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TechnicianSummaryDTO>>> GetTechnicianList()
        {
            List<TechnicianSummaryDTO> technicianList = await _context.Technicians.GetTechnicianSummaries().ToListAsync();

            if (!technicianList.Any())
            {
                return NotFound("Not technicias found");
            }

            return Ok(technicianList);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTechnician(int id, UpdateTechnicianDTO techDTO)
        {
            Technician? technician = await _context.Technicians.FindAsync(id);

            if (technician == null)
            {
                return NotFound("Technician not found");
            }
            technician.Name = techDTO.Name;
            technician.Experience = techDTO.Experience;
            technician.Phone = techDTO.Phone;
            technician.TechnicianIsActive = techDTO.TechnicianIsActive;
            technician.Status = techDTO.Status;

            await _context.SaveChangesAsync();

            return NoContent();

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTechnician(int id)
        {
            Technician? technician = await _context.Technicians
                                    .FirstOrDefaultAsync(t => t.Id == id && t.TechnicianIsActive);

            if (technician == null)
            {
                return NotFound($"Technician with id {id} not found or is already inactive.");
            }

            technician.TechnicianIsActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPatch("{id}/location")]
        public async Task<IActionResult> UpdateLocation(int id, UpdateLocationDTO locationDTO)
        {
            Technician? technician = await _context.Technicians.FirstOrDefaultAsync(t => t.Id == id && t.TechnicianIsActive);

            if (technician == null)
            {
                return NotFound($"Technician with id {id} not found or is already inactive.");
            }

            technician.Latitude = locationDTO.Latitude;
            technician.Longitude = locationDTO.Longitude;

            await _context.SaveChangesAsync();

            return NoContent();

        }
    }

}