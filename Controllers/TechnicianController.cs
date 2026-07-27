using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.Data;
using TechAir_Backend_API.DTO;
using TechAir_Backend_API.Extensions;
using Microsoft.AspNetCore.Authorization;
using MR.AspNetCore.Pagination;
using MR.EntityFrameworkCore.KeysetPagination;

namespace TechAir_Backend_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TechnicianController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IPaginationService _paginationService;

        private static readonly KeysetQueryDefinition<Technician> _TechnicianKeysetQuery = 
        KeysetQuery.Build<Technician>(b => b.Descending((x => x.Id)));

        public TechnicianController(AppDbContext context, IPaginationService paginationService)
        {
            _paginationService = paginationService;
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<Technician>> CreateTechnician(CreateTechnicianDTO techDTO)
        {
            if (await _context.Technicians.AnyAsync(t => t.Email == techDTO.Email))
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Email already in use",
                    Detail = "This email address is already registered to another technician.",
                    Status = StatusCodes.Status409Conflict
                });
            }

            Technician newTechnician = new()
            {
                Name = techDTO.Name,
                Email = techDTO.Email,
                Phone = techDTO.Phone,
                Level = techDTO.Level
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
                return NotFound(new ProblemDetails
                {
                    Title = "Technician not found",
                    Detail = $"Technician with ID {id} was not found or is inactive.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            TechnicianDTO techDTO = new()
            {
                Id = technician.Id,
                Name = technician.Name,
                Email = technician.Email,
                Phone = technician.Phone,
                Level = technician.Level,
                Status = technician.Status,
            };

            return Ok(techDTO);
        }

        [HttpGet]
        public async Task<ActionResult<KeysetPaginationResult<TechnicianSummaryDTO>>> GetTechnicianList([FromQuery] KeysetQueryModel query)
        {
            var baseQuery = _context.Technicians.Where(t => t.TechnicianIsActive);

            var PaginationResult = await _paginationService.KeysetPaginateAsync(
                source: baseQuery,
                keysetQueryDefinition: _TechnicianKeysetQuery,
                getReferenceAsync: async id => await _context.Technicians.FindAsync(int.Parse(id)),
                map: q => q.GetTechnicianSummaries(),
                queryModel: query
            );

            if (PaginationResult.Data.Count == 0)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "No technicians found",
                    Detail = "There are no active technicians registered in the system.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            return Ok(PaginationResult);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTechnician(int id, UpdateTechnicianDTO techDTO)
        {
            Technician? technician = await _context.Technicians.FindAsync(id);

            if (technician == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Technician not found",
                    Detail = $"Technician with ID {id} was not found.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            technician.Name = techDTO.Name;
            technician.Level = techDTO.Level;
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
                return NotFound(new ProblemDetails
                {
                    Title = "Technician not found",
                    Detail = $"Technician with ID {id} was not found or is already inactive.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            technician.TechnicianIsActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}/purge")]
        public async Task<IActionResult> HardDeleteTechnician(int id)
        {
            Technician? technician = await _context.Technicians.FindAsync(id);

            if(technician == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Technician not found",
                    Detail = $"Technician with ID {id} was not found.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            if(await _context.WorkOrderTechnicians.AnyAsync(wt => wt.TechnicianId == id))
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Technician has work order history",
                    Detail = "Cannot permanently delete a technician with associated work order history.",
                    Status = StatusCodes.Status409Conflict
                });
            }

            _context.Technicians.Remove(technician);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("{id}/workoders")]
        public async Task<ActionResult<IEnumerable<WorkOrderDTO>>> GetPersonalWorkOrders(int id)
        {
            if(!await _context.Technicians.AnyAsync(t => t.Id == id))
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Not technician found",
                    Detail = $"Not technician with {id} was found",
                    Status = StatusCodes.Status404NotFound
                });
            }

            List<WorkOrderDTO> workOrders = await _context.WorkOrders
                                            .Where(w => w.WorkOrderTechnicians!.Any(wt => wt.TechnicianId == id))
                                            .Select(w => new WorkOrderDTO
                                            {
                                                Id = w.Id,
                                                Type = w.Type,
                                                Status = w.Status,
                                                Priority = w.Priority,
                                                CreationDate = w.CreationDate,
                                                CompletionDate = w.CompletionDate
                                            }).Take(10)
                                            .ToListAsync();

            if(workOrders.Count == 0)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Not work orders found",
                    Detail = $"Thte technician with id: {id} doenst have any orders related",
                    Status = StatusCodes.Status404NotFound
                });
            }

            return Ok(workOrders);
        }
    }
}