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
            if(await _context.MaintenancePlans.AnyAsync(m => m.MaintenancePlanName == Plan.MaintenancePlanName))
            {
                return Conflict($"The name of: {Plan.MaintenancePlanName} has already been used");
            }
            
            var NewPlan = new MaintenancePlan
            {
                MaintenancePlanName = Plan.MaintenancePlanName,
                FrequencyInDays = Plan.FrequencyInDays,

                AssetId = Plan.AssetId,
                NextMaintenanceDate = Plan.LastMaintenanceDate.AddDays(Plan.FrequencyInDays)
            };

            var response = new MaintenancePlanDTO
            {
                Id = NewPlan.Id,
                Name = NewPlan.MaintenancePlanName,
                FrequencyInDays = NewPlan.FrequencyInDays,
                LastMaintenanceDate = NewPlan.LastMaintenanceDate,
                NextMaintenanceDate = NewPlan.NextMaintenanceDate
            };


            return Ok(response);
        }
    }
}

