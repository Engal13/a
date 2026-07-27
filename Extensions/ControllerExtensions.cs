using System.Numerics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using TechAir_Backend_API.DTO;
using TechAir_Backend_API.Models.Entities;

namespace TechAir_Backend_API.Extensions
{
    public static class ClientExtensions
    {
        public static async Task<bool> IsActiveAndExistsAsync(this IQueryable<Client> query, int id)
        {
            return await query.AnyAsync(c => c.Id == id && c.IsActive);
        }
        public static async Task<Client?> getActiveByIdAsync(this IQueryable<Client> query, int id)
        {

            return await query
                        .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
        }
        public static IQueryable<ClientListDTO> GetClientList(this IQueryable<Client> query)
        {
            return query.Select(c => new ClientListDTO
            {
                Id = c.Id,
                Name = c.Name,
                Phone = c.Phone
            });
        }
    }

   

    public static class AssetExtensions
    {
        public static async Task<bool> BelongsToClientAsync(this IQueryable<Asset> query, int assetId, int clientId)
        {
            return await query.AnyAsync(a => a.Id == assetId && a.ClientId == clientId);
        }
        public static IQueryable<AssetSummaryDTO> GetAssetSummaries(this IQueryable<Asset> query)
        {
            return query.Select(a => new AssetSummaryDTO
            {
                Id = a.Id,
                Serial = a.Serial,
                Model = a.Model,
                Brand = a.Brand
            });
        }
        public static async Task<Asset?> GetWithActiveClientByIdAsync(this IQueryable<Asset> query, int id)
        {
            return await query
                        .Include(a => a.Client)
                        .Include(a => a.AssetType)
                        .Include(a => a.Zone)
                        .Where(a => a.Client!.IsActive)
                        .FirstOrDefaultAsync(a => a.Id == id);
        }
    }

    public static class WorkOrderExtensions
    {
        public static async Task<DateTime?> GetLastWorkOrder(this IQueryable<WorkOrder> query, int assetId)
        {
            return await query
                    .Where(w => w.AssetId == assetId && w.Status == WorkOrderStatus.Completed)
                    .OrderByDescending(w => w.CompletionDate)
                    .Select(w => w.CompletionDate)
                    .FirstOrDefaultAsync();
        }

        public static IQueryable<WorkOrderDTO> GetWorkOrders(this IQueryable<WorkOrder> query)
        {
            return query.Select(w => new WorkOrderDTO
            {
                Id = w.Id,
                Status = w.Status,
                Priority = w.Priority,
                CreationDate = w.CreationDate,
                CompletionDate = w.CompletionDate
            });
        }
    }

    public static class MaintenancePlanExtension
    {
        public static async Task<MaintenancePlan?> GetActiveByIdAsync(this IQueryable<MaintenancePlan> query, int id)
        {
        return await query
                    .FirstOrDefaultAsync(m => m.Id == id && m.IsPlanActive);
        }   
        public static async Task<bool> IsActiveAndBelongsToAssetAsync(this IQueryable<MaintenancePlan> query, int PlanId, int AssetId )
        {
            return await query.AnyAsync(m => m.Id == PlanId && m.IsPlanActive && m.AssetId == AssetId);
        }
    }
    public static class TechnicianExtension
    {
        public static IQueryable<TechnicianSummaryDTO> GetTechnicianSummaries(this IQueryable<Technician> query)
        {
            return query
            .Select(t => new TechnicianSummaryDTO
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                Status = t.Status
            });
        }
    }
}