namespace AssetTrackerEF.Models.Assets;

public abstract class Asset
{
    public int Id { get; set; }
    public string ModelName { get; set; } = "";
    public string SerialNumber { get; set; } = "";
    public DateOnly PurchaseDate { get; set; }
    public decimal PriceUsd { get; set; }
    public DateOnly WarrantyExpiration { get; set; }
    public string? EmployeeName { get; set; }

    public int BrandId { get; set; }
    public Brand Brand { get; set; } = null!;
    public int AssetTypeId { get; set; }
    public AssetType AssetType { get; set; } = null!;
    public int OfficeId { get; set; }
    public Office Office { get; set; } = null!;

    protected Asset() { } // EF requires a parameterless constructor for materialization.

    protected Asset(string modelName, string serialNumber, DateOnly purchaseDate,
        decimal priceUsd, DateOnly warrantyExpiration,
        int brandId, int assetTypeId, int officeId, string? employeeName)
    {
        ModelName = modelName;
        SerialNumber = serialNumber;
        PurchaseDate = purchaseDate;
        PriceUsd = priceUsd;
        WarrantyExpiration = warrantyExpiration;
        BrandId = brandId;
        AssetTypeId = assetTypeId;
        OfficeId = officeId;
        EmployeeName = employeeName;
    }
}