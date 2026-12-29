namespace AssetTrackerEF.Models.Assets;

public class MobileAsset : Asset
{
    private MobileAsset() { } // EF uses this constructor when reading from the database.

    public MobileAsset(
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