using AssetTrackerEF.Models.Assets;

namespace AssetTrackerEF.Models;

public class Office
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Country { get; set; } = "";
    public string CurrencyCode { get; set; } = "";
    public List<Asset> Assets { get; set; } = [];
}