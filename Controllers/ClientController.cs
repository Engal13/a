using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.DTO;
using TechAir_Backend_API.Data;
using TechAir_Backend_API.Extensions;
using Microsoft.AspNetCore.Authorization;
using MR.AspNetCore.Pagination;
using MR.EntityFrameworkCore.KeysetPagination;

namespace TechAir_Backend_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IPaginationService _paginationService;

        private static readonly KeysetQueryDefinition<Client> _ClientKeysetQuery = 
        KeysetQuery.Build<Client>(b => b.Descending((x => x.Id)));

        public ClientController(AppDbContext context, IPaginationService paginationService)
        {
            _paginationService = paginationService;
            _context = context;
        }


        //Obtiene los detalles del cliente y devuelve al menos 5 activos que tenga registrados
        [HttpGet("{Id}")]
        public async Task<ActionResult<ClientDetailDTO>> GetClientDetail(int Id)
        {
            ClientDetailDTO? Client = await _context.Clients
            .Include(c => c.Assets)
            .Where(c => c.Id == Id && c.IsActive)
            .Select(c => new ClientDetailDTO
            {
               Id = c.Id,
               Name = c.Name,
               Phone = c.Phone,
               BillingAddress = c.BillingAddress,

               Assets = c.Assets.Select(a => new AssetSummaryDTO
               {
                    Id = a.Id,
                    Serial = a.Serial,
                    Model = a.Model,
                    Brand = a.Brand
               })
               .Take(5)
               .ToList(),
            }).FirstOrDefaultAsync();

            if(Client == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Client not found",
                    Detail = $"No details were found for client with ID {Id}.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            return Ok(Client);
        }

        [HttpGet("{id}/assets")]
        public async Task<ActionResult<IEnumerable<AssetSummaryDTO>>> GetClientAssets(int id)
        {
            if(!await _context.Clients.IsActiveAndExistsAsync(id))
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Client not found",
                    Detail = $"Client with ID {id} was not found or is inactive.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            List<AssetSummaryDTO> Assets = await _context.Assets
            .Where(a => a.ClientId == id)
            .GetAssetSummaries()
            .ToListAsync();

            return Ok(Assets);
        }
        [HttpPost]
        public async Task<ActionResult<Client>> CreateClient(ClientCreateDTO clientDTO)
        {
            if(await _context.Clients.AnyAsync(c => c.Email == clientDTO.Email))
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Email already in use",
                    Detail = "A client with this email address already exists.",
                    Status = StatusCodes.Status409Conflict
                });
            }

            Client newClient = new()
            {
                Name = clientDTO.Name,
                Email = clientDTO.Email,
                Phone = clientDTO.Phone,
                BillingAddress = clientDTO.BillingAddress
            };

            _context.Clients.Add(newClient);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetClientDetail), new {id = newClient.Id}, newClient);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClient(int id, ClientUpdateDTO updateDTO)
        {
            Client? client = await _context.Clients.getActiveByIdAsync(id);

            if (client == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Client not found",
                    Detail = $"Client with ID {id} was not found or is inactive.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            client.Email = updateDTO.Email;
            client.Phone = updateDTO.Phone;
            client.BillingAddress = updateDTO.BillingAddress;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClient(int id)
        {
            Client? client = await _context.Clients
            .getActiveByIdAsync(id);

            if(client == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Client not found",
                    Detail = $"Client with ID {id} was not found or is already inactive.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            client.IsActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<KeysetPaginationResult<ClientListDTO>>> GetClient(
             [FromQuery] KeysetQueryModel query,
             [FromQuery] string? Name,
             [FromQuery] string? Phone,
             [FromQuery] string? Email)
        {
            IQueryable<Client> baseQuery = _context.Clients
            .Where(c => c.IsActive)
            .AsQueryable();

            if (!string.IsNullOrWhiteSpace(Name))
            {
               baseQuery = baseQuery.Where(c => c.Name.Contains(Name));
            }
            if (!string.IsNullOrWhiteSpace(Phone))
            {
               baseQuery = baseQuery.Where(c => c.Phone.Contains(Phone));
            }
            if (!string.IsNullOrWhiteSpace(Email))
            {
               baseQuery = baseQuery.Where(c => c.Email.Contains(Email));
            }

             var PaginationResult = await _paginationService.KeysetPaginateAsync(
                source: baseQuery,
                keysetQueryDefinition: _ClientKeysetQuery,
                getReferenceAsync: async id => await _context.Clients.FindAsync(int.Parse(id)),
                map: q => q.GetClientList(),
                queryModel: query
            );

            if (PaginationResult.Data.Count == 0)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "No clients found",
                    Detail = "No client was found matching those criteria.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            return Ok(PaginationResult);
        }
    }
}
