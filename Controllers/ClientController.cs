using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.DTO;
using TechAir_Backend_API.Data;
using System.Runtime.InteropServices;
using TechAir_Backend_API.Extensions;
using System.ClientModel;

namespace TechAir_Backend_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClientController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientListDTO>>> GetClient()
        {
            List<ClientListDTO> Client = await  _context.Clients
            .Where(c => c.IsActive)
            .Select(c => new ClientListDTO
            {
                Id = c.Id,
                Name = c.Name,
                Phone = c.Phone

            })
            .ToListAsync();


            if(!Client.Any())
            {
                return NotFound("List is empty");
            }

            return Ok(Client);

        }

        //Obtiene los detalles del cliente y devuelve al menos 5 activos que tenga registrados
        [HttpGet("{Id}")]
        public async Task<ActionResult<ClientDetailDTO>> GetClientDetail(int Id)
        {
            ClientDetailDTO? Client = await  _context.Clients
            .Include(c => c.Assets)
            .Where(c => c.Id == Id)
            .Where(c => c.IsActive)
            .Select(c => new ClientDetailDTO
            {
               Id = c.Id,
               Name = c.Name,
               Phone = c.Phone,
               ServiceAddress = c.ServiceAddress,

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
                return NotFound($"No se encontro detalles de este cliente: {Id}");
            }

            return Ok(Client);
        }
        [HttpGet("{id}/assets")]
        public async Task<ActionResult<IEnumerable<AssetSummaryDTO>>> GetClientAssets(int id)
        {
            if(!await _context.Clients.IsActiveAndExistsAsync(id))
            {
                    return NotFound("No se encontro al cliente asociado");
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
                return Conflict("This email already exists");
            }
            Client newClient = new()
            {
                Name = clientDTO.Name,
                Email = clientDTO.Email,
                Phone = clientDTO.Phone,
                ServiceAddress = clientDTO.ServiceAddress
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
                return NotFound("No se encontro al cliente asociado");
            }

            client.Email = updateDTO.Email;
            client.Phone = updateDTO.Phone;
            client.ServiceAddress = updateDTO.ServiceAddress;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClient(int id)
        {
            Client? client = await _context.Clients.getActiveByIdAsync(id);

            if(client == null)
            {
                return NotFound("No se encontro al cliente asociado");
            }

            client.IsActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<ClientListDTO>>> SearchClient(
             [FromQuery] string? Name,
             [FromQuery] string? Phone,
             [FromQuery] string? Email)
             
        {
            IQueryable<Client> query = _context.Clients
            .Where(c => c.IsActive)
            .AsQueryable();
            if (!string.IsNullOrWhiteSpace(Name))
            {
               query = query.Where(c => c.Name.Contains(Name));
            }
            if (!string.IsNullOrWhiteSpace(Phone))
            {
               query = query.Where(c => c.Phone.Contains(Phone));
            }
            if (!string.IsNullOrWhiteSpace(Email))
            {
               query = query.Where(c => c.Email.Contains(Email));
            }

            List<ClientListDTO> client = await query.Select(c => new ClientListDTO
            {
                Id = c.Id,
                Name = c.Name,
                Phone = c.Phone
            }).ToListAsync(); 

            if (!client.Any())
            {
                return NotFound("No client was found that met those criteria");
            }

            return Ok(client);
        }

    }
}

