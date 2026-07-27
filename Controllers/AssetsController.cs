using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.DTO;
using TechAir_Backend_API.Data;
using System.Collections;
using TechAir_Backend_API.Extensions;
using MR.AspNetCore.Pagination;
using MR.EntityFrameworkCore.KeysetPagination;
using System.Drawing;

namespace TechAir_Backend_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IPaginationService _paginationService;

        private static readonly KeysetQueryDefinition<Asset> _AssetKeysetQuery = 
        KeysetQuery.Build<Asset>(b => b.Descending(b => b.CreatedAt).Descending(x => x.Id));

       
        public AssetsController(AppDbContext context, IPaginationService paginationService)
        {
            _paginationService = paginationService;
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<KeysetPaginationResult<AssetSummaryDTO>>> GetAssets(
            [FromQuery] KeysetQueryModel query,
            [FromQuery] string? serial,
            [FromQuery] string? brand,
            [FromQuery] string? model)
        {

            IQueryable<Asset> baseQuery = _context.Assets.Where(a => a.Client!.IsActive);

            if (!string.IsNullOrWhiteSpace(serial))
            {
                baseQuery = baseQuery.Where(a => a.Serial.Contains(serial));
            }

            if (!string.IsNullOrWhiteSpace(brand))
            {
                baseQuery = baseQuery.Where(a => a.Brand.Contains(brand));
            }

            if (!string.IsNullOrWhiteSpace(model))
            {
                baseQuery = baseQuery.Where(a => a.Model.Contains(model));
            }

            var PaginationResult = await _paginationService.KeysetPaginateAsync(
                source: baseQuery,
                keysetQueryDefinition: _AssetKeysetQuery,
                getReferenceAsync: async id => await _context.Assets.FindAsync(int.Parse(id)),
                map: q => q.GetAssetSummaries(),
                queryModel: query
            );
            
            if(PaginationResult.Data.Count == 0)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Assets not found",
                    Detail = "No active assets were found matching the criteria.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            return Ok(PaginationResult);
        }


        [HttpPost]
        public async Task<ActionResult<Asset>> CreateAsset(CreateAssetDTO assetDTO)
        {

            if (!await _context.Clients.IsActiveAndExistsAsync(assetDTO.ClientId))
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid client",
                    Detail = "The specified client does not exist or is inactive.",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            if(!await _context.AssetTypes.AnyAsync(at => at.Id == assetDTO.AssetTypeId))
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid asset type",
                    Detail = $"AssetTypeId {assetDTO.AssetTypeId} does not exist.",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            if(await _context.Assets.AnyAsync(a => a.Serial == assetDTO.Serial && a.Brand == assetDTO.Brand))
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Asset already exists",
                    Detail = $"An asset of brand '{assetDTO.Brand}' with serial '{assetDTO.Serial}' already exists. If this asset changed owners, please transfer the existing asset instead of creating a new one.",
                    Status = StatusCodes.Status409Conflict
                });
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
                return NotFound(new ProblemDetails
                {
                    Title = "Asset not found",
                    Detail = $"Asset with ID {id} was not found.",
                    Status = StatusCodes.Status404NotFound
                });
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
            Asset? asset = await _context.Assets
            .AsNoTracking()
            .GetWithActiveClientByIdAsync(id);

            if(asset == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Asset not found",
                    Detail = $"Asset with ID {id} was not found or its client is inactive.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            AssetsDetailDTO assetDTO = new(){
                Id = asset.Id,
                Serial = asset.Serial,
                Brand = asset.Brand,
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
                return NotFound(new ProblemDetails
                {
                    Title = "Asset not found",
                    Detail = $"Asset with ID {id} was not found or is already inactive.",
                    Status = StatusCodes.Status404NotFound
                });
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
                return NotFound(new ProblemDetails
                {
                    Title = "Asset not found",
                    Detail = $"Asset with ID {id} was not found.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            if (await _context.WorkOrders.AnyAsync(w => w.AssetId == id))
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Asset has work orders",
                    Detail = $"Asset with ID {id} cannot be permanently deleted because it has associated work orders.",
                    Status = StatusCodes.Status409Conflict
                });
            }
            if (await _context.MaintenancePlans.AnyAsync(m => m.AssetId == id))
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Asset has maintenance plans",
                    Detail = $"Asset with ID {id} cannot be permanently deleted because it is associated with a maintenance plan.",
                    Status = StatusCodes.Status409Conflict
                });
            }

            _context.Assets.Remove(asset);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("{asset_id}/workorders")]
        public async Task<ActionResult<AssetHistorialDTO>> GetWorkOrderHistorial(int asset_id)
        {

            if (!await _context.Assets.AnyAsync(a => a.Id == asset_id && a.IsAssetActive))
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Asset not found",
                    Detail = $"Asset with ID {asset_id} was not found or is inactive.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            List<WorkOrderHistorialDTO> workOrders = await _context.WorkOrders
                .AsNoTracking()
                .Where(w => w.AssetId == asset_id && w.Status == WorkOrderStatus.Completed)
                .Select(w => new WorkOrderHistorialDTO
                {
                    Id = w.Id,
                    CompletedAt = w.CompletionDate ?? w.CreationDate,
                    
                    TotalCost = _context.WorkOrderTechnicians.Where(wt => wt.WorkOrderId == w.Id).Sum(wt => wt.HoursWorked * wt.Technician!.HourlyRate)
                              + _context.WorkOrderSpareParts.Where(sp => sp.WorkOrderId == w.Id).Sum(sp => sp.QuantityUsed * sp.UnitCost),
                    
                    
                    // Mapeo de Técnicos
                    TechniciansHistories = _context.WorkOrderTechnicians
                        .Where(wt => wt.WorkOrderId == w.Id)
                        .Select(wt => new TechniciansHistoryDTO
                        {
                            TechnicianId = wt.TechnicianId,
                            TechnicianName = wt.Technician!.Name,
                            HoursWorked = wt.HoursWorked
                        }).ToList(),
                        
                    // Mapeo de Repuestos Usados
                    UsedParts = _context.WorkOrderSpareParts
                        .Where(sp => sp.WorkOrderId == w.Id)
                        .Select(sp => new UsedPartsDTO
                        {
                            Id = sp.SparePartId,
                            Name = sp.SparePart!.Name,
                            UnitCost = sp.UnitCost,
                            Quantity = sp.QuantityUsed
                        }).ToList(),
                        
                    // Mapeo de Fotos
                    PhotoHistories = _context.PhotoRecords
                        .Where(p => p.WorkOrderId == w.Id)
                        .Select(p => new PhotoHistoryDTO
                        {
                            PhotoId = p.Id,
                            PhotoURL = p.FilePath, 
                            Description = p.Description,
                            Type = p.Type
                        }).ToList(),
                        
                    // Mapeo de Checklist
                    ChecklistRecordHistories = _context.ChecklistRecords
                        .Where(cr => cr.WorkOrderId == w.Id)
                        .Select(cr => new ChecklistRecordHistoryDTO
                        {
                            ChecklistRecordId = cr.ChecklistItemId, 
                            ItemName = cr.ChecklistItem!.TaskDescription,
                            Status = cr.Status,
                            Notes = cr.Notes
                        }).ToList()
                })
                .OrderByDescending(w => w.CompletedAt) 
                .ToListAsync();

            if(workOrders.Count == 0)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "No work orders related",
                    Detail = $"The asset {asset_id} has no previous work orders",
                    Status = StatusCodes.Status404NotFound
                });
            }

            AssetHistorialDTO result = new()
            {
                Id = asset_id,
                WorkOrderHistorials = workOrders
            };

            return Ok(result);
        }
    }
}