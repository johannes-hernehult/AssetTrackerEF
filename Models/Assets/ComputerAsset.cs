namespace AssetTrackerEF.Models.Assets;

public class ComputerAsset : Asset
{
    private ComputerAsset() { }

    public ComputerAsset(
        string modelName,
        string serialNumber, DateOnly purchaseDate,
        decimal priceUsd, DateOnly warrantyExpiration,
        int brandId,
        int assetTypeId,
        int officeId,
        string? employeeName = null)
        : base(modelName, serialNumber, purchaseDate, priceUsd, warrantyExpiration,
            brandId, assetTypeId, officeId, employeeName) { }
}