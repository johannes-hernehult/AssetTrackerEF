using AssetTrackerEF.Data;
using AssetTrackerEF.Models;
using AssetTrackerEF.Models.Assets;
using Microsoft.EntityFrameworkCore;

namespace AssetTrackerEF.Services;

public class AssetService
{
    public async Task<List<Asset>> GetAllAsync()
    {
        using var context = new AppDbContext();
        return await context.Assets
            // Navigation properties are not loaded by default, so include them for display.
            .Include(a => a.Brand)
            .Include(a => a.AssetType)
            .Include(a => a.Office)
            .OrderBy(a => a.Id)
            .ToListAsync();
    }

    public async Task<(List<AssetType> Types, List<Brand> Brands, List<Office> Offices)> GetOptionsAsync()
    {
        using var context = new AppDbContext();
        return (await context.AssetTypes.OrderBy(t => t.Id).ToListAsync(),
                await context.Brands.OrderBy(b => b.Name).ToListAsync(),
                await context.Offices.OrderBy(o => o.Id).ToListAsync());
    }

    public async Task<bool> SerialExistsAsync(string serial, int excludeId = 0)
    {
        using var context = new AppDbContext();
        return await context.Assets.AnyAsync(a => a.SerialNumber == serial && a.Id != excludeId);
    }

    public async Task<Asset?> GetByIdAsync(int id)
    {
        using var context = new AppDbContext();
        return await context.Assets.FindAsync(id);
    }

    public async Task UpdateAsync(Asset asset)
    {
        using var context = new AppDbContext();
        context.Assets.Update(asset);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Asset asset)
    {
        using var context = new AppDbContext();
        context.Assets.Remove(asset);
        await context.SaveChangesAsync();
    }

    public async Task AddAsync(AssetType type, string model, string serial, DateOnly purchased,
        decimal price, DateOnly warranty, int brandId, int officeId, string? employee)
    {
        // Store the category-specific subclass so EF can use its discriminator.
        Asset asset = type.Category switch
        {
            AssetCategory.Computer => new ComputerAsset(model, serial, purchased, price, warranty, brandId, type.Id, officeId, employee),
            AssetCategory.Mobile => new MobileAsset(model, serial, purchased, price, warranty, brandId, type.Id, officeId, employee),
            AssetCategory.Office => new OfficeAsset(model, serial, purchased, price, warranty, brandId, type.Id, officeId, employee),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };

        using var context = new AppDbContext();
        context.Assets.Add(asset);
        await context.SaveChangesAsync();
    }
}