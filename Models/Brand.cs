using AssetTrackerEF.Models.Assets;

namespace AssetTrackerEF.Models;

public class Brand
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Asset> Assets { get; set; } = [];
}