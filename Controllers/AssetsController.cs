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
            
            var Asset = await _context.Assets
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
           
            var query = _context.Assets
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

            var assets = await query.GetAssetSummaries().ToListAsync(); 

            if (!assets.Any())
            {
                return NotFound("No equipment was found that met those criteria.");
            }

            return Ok(assets);
        }


        [HttpPost]
        public async Task<ActionResult<Asset>> CreateAsset(CreateAssetDTO assetDTO)
        {

           var clientActive = await _context.Clients.IsActiveAndExistsAsync(assetDTO.ClientId);
            if (!clientActive)
            {
                return BadRequest("Inactive client");
            }

            if(await _context.Assets.AnyAsync(a => a.Serial == assetDTO.Serial))
            {
                return Conflict("This Assets already exists");
            }

            var newAsset = new Asset
            {
                Serial = assetDTO.Serial,
                Brand = assetDTO.Brand,
                Model = assetDTO.Model,
                CapacityValue = assetDTO.CapacityValue,
                CapacityUnit = assetDTO.CapacityUnit,
                PhysicalLocation = assetDTO.PhysicalLocation,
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
            var asset = await _context.Assets.GetWithActiveClientByIdAsync(id);

            if(asset == null)
            {
                return NotFound($"Asset not found with the id: {id}"); 
            }

             asset.Brand = updateAssetDTO.Brand;
             asset.Model = updateAssetDTO.Model;
             asset.CapacityValue = updateAssetDTO.CapacityValue;
             asset.CapacityUnit = updateAssetDTO.CapacityUnit;
             asset.PhysicalLocation = updateAssetDTO.PhysicalLocation;
             
             await _context.SaveChangesAsync();

             return NoContent();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AssetsDetailDTO>> GetAssetDetail(int id)
        {
            var asset = await _context.Assets.GetWithActiveClientByIdAsync(id);

            if(asset == null)
            {
                return NotFound($"Asset not found with the id: {id} (or its client is inactive)");
            }
            
            var assetDTO = new AssetsDetailDTO{
                Id = asset.Id,
                Serial = asset.Serial,
                Model = asset.Model,
                CapacityValue = asset.CapacityValue,
                CapacityUnit = asset.CapacityUnit,
                PhysicalLocation = asset.PhysicalLocation,
                ClientId = asset.ClientId,
                ClientName = asset.Client!.Name,
                AssetTypeId = asset.AssetTypeId,
                AssetTypeName = asset.AssetType!.Name};

            return Ok(assetDTO);

        }
    }
}