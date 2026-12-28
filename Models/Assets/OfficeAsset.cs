namespace AssetTrackerEF.Models.Assets;

public class OfficeAsset : Asset
{
    private OfficeAsset() { }

    public OfficeAsset(
        string modelName,
        string serialNumber, DateOnly purchaseDate,
        decimal priceUsd, DateOnly warrantyExpiration,
        int brandId,
        int assetTypeId,
        int officeId,
        string? employeeName = null)
        : base(modelName, serialNumber, purchaseDate, priceUsd, warrantyExpiration,
            brandId, assetTypeId, officeId, employeeName)
    { }
}