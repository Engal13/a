using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.DTO;
using TechAir_Backend_API.Data;
using TechAir_Backend_API.Extensions;
using TechAir_Backend_API.Models.JoinTables;
using TechAir_Backend_API.Services;
using Microsoft.AspNetCore.Authorization;
using System.IO;
using MR.AspNetCore.Pagination;
using MR.EntityFrameworkCore.KeysetPagination;

namespace TechAir_Backend_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkOrderController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ITechnicianAssignmentService _technicianAssignmentService;

        private readonly IPaginationService _paginationService;

        private static readonly KeysetQueryDefinition<WorkOrder> _WorkOrderKeysetQuery = 
        KeysetQuery.Build<WorkOrder>(b => b.Descending((x => x.Id)));

        public WorkOrderController(AppDbContext context, ITechnicianAssignmentService technicianAssignment, IPaginationService paginationService)
        {
            _paginationService = paginationService;
            _context = context;
            _technicianAssignmentService = technicianAssignment;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WorkOrderDetailDTO>> GetWorkOrderDetail(int id)
        {
            WorkOrder? WorkOrder = await _context.WorkOrders
                .Include(w => w.Client)
                .Include(w => w.MaintenancePlan)
                .Include(w => w.Asset)
                    .ThenInclude(a => a!.AssetType)
                .FirstOrDefaultAsync(w => w.Id == id);

            if (WorkOrder == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Work order not found",
                    Detail = $"Work order with ID {id} does not exist.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            WorkOrderDetailDTO WorkOrderDetailDTO = new()
            {
                Id = WorkOrder.Id,
                Status = WorkOrder.Status,
                Priority = WorkOrder.Priority,
                Description = WorkOrder.Description,
                Type = WorkOrder.Type,

                AssetId = WorkOrder.AssetId,
                Serial = WorkOrder.Asset!.Serial,
                AssetTypeId = WorkOrder.Asset.AssetTypeId,
                AssetTypeName = WorkOrder.Asset.AssetType!.Name,

                ZoneId = WorkOrder.Asset.ZoneId,
                ZoneName = WorkOrder.Asset.Zone!.Name + WorkOrder.Asset.Zone.City,
                ExactAddress = WorkOrder.Asset.ExactAddress,
                ReferencePoint = WorkOrder.Asset.ReferencePoint,

                ClientId = WorkOrder.ClientId,
                ClientName = WorkOrder.Client!.Name,

                MaintenancePlanId = WorkOrder.MaintenancePlanId,
                MaintenancePlanName = WorkOrder.MaintenancePlan?.MaintenancePlanName ?? "Correctivo / No plan",

                CreationDate = WorkOrder.CreationDate,
                CompletionDate = WorkOrder.CompletionDate
            };

            return Ok(WorkOrderDetailDTO);
        }


        [HttpGet]
        public async Task<ActionResult<KeysetPaginationResult<WorkOrderDTO>>> SearchWorkOrder(
            [FromQuery] KeysetQueryModel query,
            [FromQuery] int? id,
            [FromQuery] string? AssetName,
            [FromQuery] string? ClientName)
        {
            IQueryable<WorkOrder> baseQuery = _context.WorkOrders.AsQueryable();

            if (id.HasValue)
            {
                baseQuery = baseQuery.Where(w => w.Id == id);
            }

            if (!string.IsNullOrWhiteSpace(ClientName))
            {
                baseQuery = baseQuery.Where(w => w.Client!.Name.Contains(ClientName));
            }

            if (!string.IsNullOrWhiteSpace(AssetName))
            {
                baseQuery = baseQuery.Where(w => w.Asset!.AssetType!.Name.Contains(AssetName) || w.Asset.Serial.Contains(AssetName));
            }

            var PaginationResult = await _paginationService.KeysetPaginateAsync(
                source: baseQuery,
                keysetQueryDefinition: _WorkOrderKeysetQuery,
                getReferenceAsync: async id => await _context.WorkOrders.FindAsync(int.Parse(id)),
                map: q => q.GetWorkOrders(),
                queryModel: query
            );

            if (PaginationResult.Data.Count == 0)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "No work orders found",
                    Detail = "No work orders were found matching the search criteria.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            return Ok(PaginationResult);
        }

        [HttpPost]
        public async Task<ActionResult<WorkOrder>> CreateWorkOrder(CreateWorkOrderDTO workOrderDTO)
        {
            if (!await _context.Clients.IsActiveAndExistsAsync(workOrderDTO.ClientId!.Value))
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid client",
                    Detail = "The specified client does not exist or is inactive.",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            if (!await _context.Assets.BelongsToClientAsync(workOrderDTO.AssetId, workOrderDTO.ClientId!.Value))
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Asset does not belong to client",
                    Detail = $"Asset with ID {workOrderDTO.AssetId} does not belong to client with ID {workOrderDTO.ClientId}.",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            if (workOrderDTO.MaintenancePlanId.HasValue && !await _context.MaintenancePlans.IsActiveAndBelongsToAssetAsync(workOrderDTO.MaintenancePlanId.Value, workOrderDTO.AssetId))
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid maintenance plan",
                    Detail = $"Maintenance plan with ID {workOrderDTO.MaintenancePlanId} does not exist, is inactive, or belongs to a different asset.",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            WorkOrder newWorkOrder = new()
            {
                Description = workOrderDTO.Description,
                Type = workOrderDTO.Type,
                Priority = workOrderDTO.Priority,
                MaintenancePlanId = workOrderDTO.MaintenancePlanId,
                ClientId = workOrderDTO.ClientId.Value,
                AssetId = workOrderDTO.AssetId,
            };

            _context.WorkOrders.Add(newWorkOrder);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetWorkOrderDetail), new { id = newWorkOrder.Id }, newWorkOrder);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, UpdateWorkOderDTO updateWorkOderDTO)
        {
            WorkOrder? WorkOrder = await _context.WorkOrders.FindAsync(id);

            if (WorkOrder == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Work order not found",
                    Detail = $"Work order with ID {id} does not exist.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            WorkOrder.Status = updateWorkOderDTO.NewStatus;

            if (WorkOrder.Status == WorkOrderStatus.Completed)
            {
                WorkOrder.CompletionDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPatch("{id}/cancel")]
        public async Task<IActionResult> CancelledWorkOrder(int id)
        {
            WorkOrder? workOrder = await _context.WorkOrders
                                    .Include(w => w.WorkOrderTechnicians!)
                                        .ThenInclude(wt => wt.Technician)
                                    .FirstOrDefaultAsync(w => w.Id == id);

            if (workOrder == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Work order not found",
                    Detail = $"Work order with ID {id} was not found.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            workOrder.Status = WorkOrderStatus.Cancelled;

            foreach (var relation in workOrder.WorkOrderTechnicians!)
            {
                if (relation.Technician != null)
                {
                    relation.Technician.Status = TechnicianStatus.Available;
                }
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("{workorder_id}/assign")]
        public async Task<IActionResult> AssignTechnician(int workorder_id)
        {
            var result = await _technicianAssignmentService.AssignBestTechnicianAsync(workorder_id);

            if(!result.Success)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Assignment failed",
                    Detail = result.Message,
                    Status = StatusCodes.Status404NotFound
                });
            }

            return Ok(result);
        }

        [HttpPost("{workorder_id}/spareparts")]
        public async Task<IActionResult> SparePartWorkOrder(int workorder_id, WorkOrderSparePartDTO dto)
        {
            if(!await _context.WorkOrders.AnyAsync(w => w.Id == workorder_id))
            {
                return NotFound();
            }

            foreach(var (sparepartsid, quantity) in dto.SparePartsUsed)
            {
                SparePart? sparePart = await _context.SpareParts.FindAsync(sparepartsid);

                if(sparePart == null)
                {
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Repuesto no encontrado",
                        Detail = $"El repuesto {sparepartsid} no existe en el inventario",
                        Status = StatusCodes.Status400BadRequest
                    });
                }

                if(quantity > sparePart.AvailableQuantity)
                {
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Cantidad invalida",
                        Detail = $"El repuesto {sparepartsid} no tiene suficiente stock. Solicitado: {quantity}, Disponible: {sparePart.AvailableQuantity}",
                        Status = StatusCodes.Status400BadRequest

                    });
                }

                sparePart.AvailableQuantity -= quantity;

                WorkOrderSparePart report = new()
                {
                    WorkOrderId = workorder_id,
                    SparePartId = sparepartsid,
                    QuantityUsed = quantity,
                    UnitCost = sparePart.UnitCost
                };

                _context.WorkOrderSpareParts.Add(report);
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut("{workorder_id}/technician/hours")]
        public async Task<IActionResult> UpdateWorkTechnician(int workorder_id, UpdateWorkOderTechDTO dto)
        {
            if(!await _context.WorkOrders.AnyAsync(w => w.Id == workorder_id))
            {
                return NotFound();
            }
            
            List<WorkOrderTechnician> workOrder = await _context.WorkOrderTechnicians.Where(wt => wt.WorkOrderId == workorder_id).ToListAsync();

            foreach(var (technician_id, hours) in dto.TechniciasToEdit)
            {

                WorkOrderTechnician? tech = workOrder.FirstOrDefault(t => t.TechnicianId == technician_id);

                if(tech == null)
                {
                    return NotFound();
                }

                tech.HoursWorked += hours;
            }

            await _context.SaveChangesAsync();

            return NoContent();

        }

        [HttpPost("{workorder_id}/photos")]
        public async Task<IActionResult> UploadPhoto(int workorder_id, [FromForm] UploadPhotoDTO dto)
        {
            if (!await _context.WorkOrders.AnyAsync(w => w.Id == workorder_id))
            {
                return NotFound(new ProblemDetails 
                {
                     Title = "Orden no encontrada", 
                     Detail = $"La orden {workorder_id} no existe.", 
                     Status = StatusCodes.Status404NotFound 
                });
            }

            if (dto.File == null || dto.File.Length == 0)
            {
                return BadRequest("El archivo está vacío o no fue enviado.");
            }

            // Asegurarnos de que exista la carpeta de destino
            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "photos");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // Generar nombre único y guardar físicamente el archivo
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + dto.File.FileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await dto.File.CopyToAsync(fileStream);
            }

            // Guardar registro en base de datos
            PhotoRecord photoRecord = new()
            {
                WorkOrderId = workorder_id,
                FilePath = $"/uploads/photos/{uniqueFileName}",
                Description = dto.Description,
                Type = dto.Type,
                UploadDate = DateTime.UtcNow
            };

            _context.PhotoRecords.Add(photoRecord);
            await _context.SaveChangesAsync();

            return Ok(photoRecord);
        }

        [HttpPost("{workorder_id}/checklist-records")]
        public async Task<IActionResult> SaveChecklistRecords(int workorder_id, UpdateChecklistRecordDTO dto)
        {
            if (!await _context.WorkOrders.AnyAsync(w => w.Id == workorder_id))
            {
                return NotFound(new ProblemDetails 
                { 
                    Title = "Orden no encontrada", Detail = $"La orden {workorder_id} no existe.", 
                    Status = StatusCodes.Status404NotFound 
                });
            }

            // Cargamos los registros de checklist existentes para esta orden si los hay
            var existingRecords = await _context.ChecklistRecords
                .Where(cr => cr.WorkOrderId == workorder_id)
                .ToListAsync();

            foreach (var item in dto.Items)
            {
                // Verificamos si la tarea (ChecklistItem) existe en la base de datos
                if (!await _context.ChecklistItems.AnyAsync(ci => ci.Id == item.ChecklistItemId))
                {
                    return BadRequest(new ProblemDetails 
                    { 
                        Title = "Item no encontrado", 
                        Detail = $"La tarea con ID {item.ChecklistItemId} no existe.", 
                        Status = StatusCodes.Status400BadRequest 
                    });
                }

                // Buscamos si ya había un registro de esta tarea para esta orden
                var existingRecord = existingRecords.FirstOrDefault(cr => cr.ChecklistItemId == item.ChecklistItemId);

                if (existingRecord != null)
                {
                    // Actualizar el existente
                    existingRecord.Status = item.Status;
                    existingRecord.Notes = item.Notes;
                }
                else
                {
                    // Crear uno nuevo
                    ChecklistRecord newRecord = new()
                    {
                        WorkOrderId = workorder_id,
                        ChecklistItemId = item.ChecklistItemId,
                        Status = item.Status,
                        Notes = item.Notes
                    };
                    _context.ChecklistRecords.Add(newRecord);
                }
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("{id}/invoice")]
        public async Task<ActionResult<InvoiceDTO>> GetInvoice(int id)
        {
            WorkOrder? workOrder = await _context.WorkOrders
                .AsNoTracking()
                .Include(w => w.Client)
                .Include(w => w.Asset)
                .FirstOrDefaultAsync(w => w.Id == id);

            if (workOrder == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Work Order not found",
                    Detail = $"Work order with ID {id} was not found.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            if (workOrder.Status != WorkOrderStatus.Completed && workOrder.Status != WorkOrderStatus.Invoiced)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid Work Order Status",
                    Detail = "You can only generate an invoice for completed work orders.",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            List<InvoiceLaborItemDTO> laborItems = await _context.WorkOrderTechnicians
                .Where(wt => wt.WorkOrderId == id)
                .Select(wt => new InvoiceLaborItemDTO
                {
                    TechnicianName = wt.Technician!.Name,
                    HoursWorked = wt.HoursWorked,
                    HourlyRate = wt.Technician.HourlyRate
                })
                .ToListAsync();
            
             if(laborItems.Count == 0)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Not laborItems found",
                    Detail = $"Technicians Records for the order {id} were not found",
                    Status = StatusCodes.Status404NotFound
                });
            }

            List<InvoiceSparePartItemDTO> sparePartItems = await _context.WorkOrderSpareParts
                .Where(sp => sp.WorkOrderId == id)
                .Select(sp => new InvoiceSparePartItemDTO
                {
                    SparePartName = sp.SparePart!.Name,
                    Quantity = sp.QuantityUsed,
                    UnitCost = sp.UnitCost
                })
                .ToListAsync();

            if(sparePartItems.Count == 0)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Not spare part founds",
                    Detail = $"SpareParts Records for the order {id} were not found",
                    Status = StatusCodes.Status404NotFound
                });
            }

            InvoiceDTO invoice = new()
            {
                WorkOrderId = workOrder.Id,
                CompletionDate = workOrder.CompletionDate,
                ClientName = workOrder.Client!.Name,
                ClientEmail = workOrder.Client.Email,
                ClientBillingAddress = workOrder.Client.BillingAddress,
                AssetSerial = workOrder.Asset!.Serial,
                AssetModel = workOrder.Asset.Model,
                LaborItems = laborItems,
                SparePartItems = sparePartItems,
                SubtotalLabor = laborItems.Sum(l => l.Total),
                SubtotalSpareParts = sparePartItems.Sum(sp => sp.Total)
            };

            return Ok(invoice);
        }
    }
}