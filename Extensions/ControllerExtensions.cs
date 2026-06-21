using Microsoft.EntityFrameworkCore;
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

            return await query.FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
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
                        .Where(a => a.Client!.IsActive)
                        .FirstOrDefaultAsync(a => a.Id == id);
        }
    }
}