using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.DTO;
using TechAir_Backend_API.Data;
using System.Collections;
using TechAir_Backend_API.Extensions;

namespace TechAir_Backend_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AssetsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AssetSummaryDTO>>> GetAsset()
        {
            
            List<AssetSummaryDTO> Asset = await _context.Assets
            .Where(a => a.Client!.IsActive)
            .GetAssetSummaries()
            .ToListAsync();

            if(!Asset.Any())
            {
                return NotFound("Assets not found");
            }

            return Ok(Asset);
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<AssetSummaryDTO>>> SearchAssets(
             [FromQuery] string? serial,
             [FromQuery] string? brand,
             [FromQuery] string? model)
        {
           
            IQueryable<Asset> query = _context.Assets
                .Where(a => a.Client!.IsActive)
                .AsQueryable(); 

            if (!string.IsNullOrWhiteSpace(serial))
            {
                query = query.Where(a => a.Serial.Contains(serial));
            }

            if (!string.IsNullOrWhiteSpace(brand))
            {
                query = query.Where(a => a.Brand.Contains(brand));
            }

            if (!string.IsNullOrWhiteSpace(model))
            {
                query = query.Where(a => a.Model.Contains(model));
            }

            List<AssetSummaryDTO> assets = await query.GetAssetSummaries().ToListAsync(); 

            if (!assets.Any())
            {
                return NotFound("No equipment was found that met those criteria.");
            }

            return Ok(assets);
        }


        [HttpPost]
        public async Task<ActionResult<Asset>> CreateAsset(CreateAssetDTO assetDTO)
        {

            if (!await _context.Clients.IsActiveAndExistsAsync(assetDTO.ClientId))
            {
                return BadRequest("Inactive client");
            }

            if(!await _context.AssetTypes.AnyAsync(at => at.Id == assetDTO.AssetTypeId))
            {
                return BadRequest($"AssetTypeId {assetDTO.AssetTypeId} doenst exists");
            }

            if(await _context.Assets.AnyAsync(a => a.Serial == assetDTO.Serial && a.Brand == assetDTO.Brand))
            {
                return Conflict($"An asset of brand '{assetDTO.Brand}' with serial '{assetDTO.Serial}' already exists. If this asset changed owners, please transfer the existing asset instead of creating a new one.");
            }

            Asset newAsset = new()
            {
                Serial = assetDTO.Serial,
                Brand = assetDTO.Brand,
                Model = assetDTO.Model,
                CapacityValue = assetDTO.CapacityValue,
                CapacityUnit = assetDTO.CapacityUnit,
                ZoneId = assetDTO.ZoneId,
                ExactAddress = assetDTO.ExactAddress,
                ReferencePoint = assetDTO.ReferencePoint,
                ClientId = assetDTO.ClientId,
                AssetTypeId = assetDTO.AssetTypeId
                
            };

            _context.Assets.Add(newAsset);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAssetDetail), new {id = newAsset.Id}, newAsset);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsset(int id, UpdateAssetDTO updateAssetDTO)
        {
            Asset? asset = await _context.Assets.GetWithActiveClientByIdAsync(id);

            if(asset == null)
            {
                return NotFound($"Asset not found with the id: {id}"); 
            }

             asset.Brand = updateAssetDTO.Brand;
             asset.Model = updateAssetDTO.Model;
             asset.CapacityValue = updateAssetDTO.CapacityValue;
             asset.CapacityUnit = updateAssetDTO.CapacityUnit;
             asset.ZoneId = updateAssetDTO.ZoneId;
             asset.ExactAddress = updateAssetDTO.ExactAddress;
             asset.ReferencePoint = updateAssetDTO.ReferencePoint;
             
             await _context.SaveChangesAsync();

             return NoContent();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AssetsDetailDTO>> GetAssetDetail(int id)
        {
            Asset? asset = await _context.Assets.GetWithActiveClientByIdAsync(id);

            if(asset == null)
            {
                return NotFound($"Asset not found with the id: {id} (or its client is inactive)");
            }
            
            AssetsDetailDTO assetDTO = new(){
                Id = asset.Id,
                Serial = asset.Serial,
                Model = asset.Model,
                CapacityValue = asset.CapacityValue,
                CapacityUnit = asset.CapacityUnit,
                ZoneId = asset.ZoneId,
                ZoneName = asset.Zone!.Name,
                ExactAddress = asset.ExactAddress,
                ReferencePoint = asset.ReferencePoint,
                
                ClientId = asset.ClientId,
                ClientName = asset.Client!.Name,
                AssetTypeId = asset.AssetTypeId,
                AssetTypeName = asset.AssetType!.Name};

            return Ok(assetDTO);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActive(int id)
        {
            Asset? asset = await _context.Assets.FirstOrDefaultAsync(a => a.Id == id && a.IsAssetActive);

            if(asset == null)
            {
                return NotFound($"Asset {id} not found or already inactive");
            }

            asset.IsAssetActive = false;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}/purge")]
        public async Task<IActionResult> PurgeAsset(int id)
        {
            Asset? asset = await _context.Assets.FindAsync(id);
            if (asset == null)
            {
                return NotFound($"Asset {id} not found");
            }

            if (await _context.WorkOrders.AnyAsync(w => w.AssetId == id))
            {
                return Conflict($"Asset {id} already has a work order");
            }
            if (await _context.MaintenancePlans.AnyAsync(m => m.AssetId == id))
            {
                return Conflict($"Asset {id} is already on a plan");
            }

            _context.Assets.Remove(asset);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}