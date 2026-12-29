using AssetTrackerEF.Data;
using AssetTrackerEF.Models;
using Microsoft.EntityFrameworkCore;

namespace AssetTrackerEF.Services;

public class BrandService : ILookupService
{
    public async Task<List<LookupItem>> GetAllAsync()
    {
        using var context = new AppDbContext();
        return await context.Brands.OrderBy(b => b.Name)
            .Select(b => new LookupItem(b.Id, b.Name, b.Assets.Count, ""))
            .ToListAsync();
    }

    public async Task<bool> NameExistsAsync(string name, int excludeId = 0)
    {
        using var context = new AppDbContext();
        return await context.Brands.AnyAsync(b => b.Name == name && b.Id != excludeId);
    }

    public async Task AddAsync(string name)
    {
        using var context = new AppDbContext();
        context.Brands.Add(new Brand { Name = name });
        await context.SaveChangesAsync();
    }

    public async Task RenameAsync(int id, string name)
    {
        using var context = new AppDbContext();
        // ExecuteUpdate changes the database directly without loading or tracking the entity.
        await context.Brands.Where(b => b.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(b => b.Name, name));
    }

    public async Task DeleteAsync(int id)
    {
        using var context = new AppDbContext();
        // ExecuteDelete removes matching rows directly without loading or tracking them.
        await context.Brands.Where(b => b.Id == id).ExecuteDeleteAsync();
    }
}