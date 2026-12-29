namespace AssetTrackerEF.Services;

public record LookupItem(int Id, string Name, int AssetCount, string Info = "");

public interface ILookupService
{
    Task<List<LookupItem>> GetAllAsync();
    Task<bool> NameExistsAsync(string name, int excludeId = 0);
    Task RenameAsync(int id, string name);
    Task DeleteAsync(int id);
}