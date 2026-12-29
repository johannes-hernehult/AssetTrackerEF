using AssetTrackerEF.Data;
using AssetTrackerEF.Models;
using Microsoft.EntityFrameworkCore;

namespace AssetTrackerEF.Services;

public class AssetTypeService : ILookupService
{
    public async Task<List<LookupItem>> GetAllAsync()
    {
        using var context = new AppDbContext();
        var types = await context.AssetTypes.OrderBy(t => t.Category).ThenBy(t => t.Name)
            .Select(t => new { t.Id, t.Name, t.Assets.Count, t.Category })
            .ToListAsync();

        return types.Select(t => new LookupItem(t.Id, t.Name, t.Count, t.Category.ToString())).ToList();
    }

    public async Task<bool> NameExistsAsync(string name, int excludeId = 0)
    {
        using var context = new AppDbContext();
        return await context.AssetTypes.AnyAsync(t => t.Name == name && t.Id != excludeId);
    }

    public async Task AddAsync(string name, AssetCategory category)
    {
        using var context = new AppDbContext();
        context.AssetTypes.Add(new AssetType { Name = name, Category = category });
        await context.SaveChangesAsync();
    }

    public async Task RenameAsync(int id, string name)
    {
        using var context = new AppDbContext();
        // ExecuteUpdate changes the database directly without loading or tracking the entity.
        await context.AssetTypes.Where(t => t.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.Name, name));
    }

    public async Task DeleteAsync(int id)
    {
        using var context = new AppDbContext();
        // ExecuteDelete removes matching rows directly without loading or tracking them.
        await context.AssetTypes.Where(t => t.Id == id).ExecuteDeleteAsync();
    }
}