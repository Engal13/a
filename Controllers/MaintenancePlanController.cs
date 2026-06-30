using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.DTO;
using TechAir_Backend_API.Data;
using System.Runtime.InteropServices;
using TechAir_Backend_API.Extensions;

namespace TechAir_Backend_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaintenancePlanController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MaintenancePlanController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<MaintenancePlanDTO>> CreateMaintenance(CreateMaintenancePlanDTO Plan)
        {
            if (await _context.MaintenancePlans.AnyAsync(m => m.MaintenancePlanName == Plan.MaintenancePlanName))
            {
                return Conflict($"The name of: {Plan.MaintenancePlanName} has already been used");
            }


            DateTime? lastCompletionDate = await _context.WorkOrders.GetLastWorkOrder(Plan.AssetId);

            DateTime baseDate = DateTime.UtcNow;

            if(Plan.LastMaintenanceDate.HasValue)
            {
        
                baseDate = Plan.LastMaintenanceDate.Value;
            }
            else if (lastCompletionDate.HasValue)
            {
                baseDate = lastCompletionDate.Value;
            }
           

            MaintenancePlan NewPlan = new()
            {
                MaintenancePlanName = Plan.MaintenancePlanName,
                FrequencyInDays = Plan.FrequencyInDays,


                AssetId = Plan.AssetId,
                LastMaintenanceDate = baseDate,
                NextMaintenanceDate = baseDate.AddDays(Plan.FrequencyInDays)
            };

            _context.MaintenancePlans.Add(NewPlan);
            await _context.SaveChangesAsync();

            MaintenancePlanDTO response = new()
            {
                Id = NewPlan.Id,
                Name = NewPlan.MaintenancePlanName,
                FrequencyInDays = NewPlan.FrequencyInDays,
                LastMaintenanceDate = NewPlan.LastMaintenanceDate,
                NextMaintenanceDate = NewPlan.NextMaintenanceDate
            };


            return Ok(response);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MaintenancePlanDTO>>> GetMaintenancePlans()
        {

            List<MaintenancePlanDTO> maintenancePlanDTOs = await _context.MaintenancePlans
            .Where(m => m.IsPlanActive)
            .Select(m => new MaintenancePlanDTO
            {
                Id = m.Id,
                Name = m.MaintenancePlanName,
                FrequencyInDays = m.FrequencyInDays,
                LastMaintenanceDate = m.LastMaintenanceDate,
                NextMaintenanceDate = m.NextMaintenanceDate
            }).ToListAsync();

            if (!maintenancePlanDTOs.Any())
            {
                return NotFound("Not Maintenance found");
            }

            return Ok(maintenancePlanDTOs);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMaintenancePlan(int id)
        {
            
            MaintenancePlan? plan = await _context.MaintenancePlans.GetActiveByIdAsync(id);

            if (plan == null)
            {
                return NotFound($"Maintenance Plan with id: {id} not found or is already inactive");
            }

            // Aplicamos el Soft Delete
            plan.IsPlanActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateMaintenancePlan(UpdateMaintenancePlanDTO updateDTO, int id)
        {
            MaintenancePlan? maintenancePlan = await _context.MaintenancePlans.FindAsync(id);
            if(maintenancePlan == null)
            {
                return NotFound($"The maintenance plan {id} doenst exist");
            }

            if(!await _context.Assets.AnyAsync(a => a.Id == updateDTO.AssetId))
            {
                return NotFound($"Asset {updateDTO.AssetId} doenst exists");
            }
            maintenancePlan.FrequencyInDays = updateDTO.FrequencyInDays;
            maintenancePlan.LastMaintenanceDate = updateDTO.LastMaintenanceDate;
            maintenancePlan.IsPlanActive = updateDTO.IsPlanActive;
            maintenancePlan.AssetId = updateDTO.AssetId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}/purge")]
        public async Task<IActionResult> PurgePlan(int id)
        {
            MaintenancePlan? plan = await _context.MaintenancePlans.FindAsync(id);

            if(plan == null)
            {
                return NotFound($"The maintenance plan {id} doenst exist");
            }

            if(await _context.WorkOrders.AnyAsync(w => w.MaintenancePlanId == id))
            {
                return Conflict("Plan has associated work orders, use soft delete only.");
            }

            _context.Remove(plan);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }


}


