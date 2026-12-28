using AssetTrackerEF.Models.Assets;

namespace AssetTrackerEF.Models;

public class AssetType
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public AssetCategory Category { get; set; }
    public List<Asset> Assets { get; set; } = [];
}