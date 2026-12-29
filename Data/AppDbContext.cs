using AssetTrackerEF.Models;
using AssetTrackerEF.Models.Assets;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace AssetTrackerEF.Data;

public class AppDbContext : DbContext
{
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<AssetType> AssetTypes => Set<AssetType>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Office> Offices => Set<Office>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build();

        options.UseSqlServer(config.GetConnectionString("Default"));
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        // TPH inheritance uses one Assets table with a discriminator for each subclass.
        model.Entity<ComputerAsset>();
        model.Entity<MobileAsset>();
        model.Entity<OfficeAsset>();

        model.Entity<Asset>(asset =>
        {
            asset.Property(a => a.PriceUsd).HasPrecision(18, 2); // Store USD with two decimal places.
            asset.HasIndex(a => a.SerialNumber).IsUnique();

            asset.HasOne(a => a.Brand)
                .WithMany(b => b.Assets)
                .HasForeignKey(a => a.BrandId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent deleting a referenced brand.

            asset.HasOne(a => a.AssetType)
                .WithMany(t => t.Assets)
                .HasForeignKey(a => a.AssetTypeId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent deleting a referenced asset type.

            asset.HasOne(a => a.Office)
                .WithMany(o => o.Assets)
                .HasForeignKey(a => a.OfficeId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent deleting a referenced office.
        });

        model.Entity<Brand>().HasIndex(b => b.Name).IsUnique();
        model.Entity<AssetType>().HasIndex(t => t.Name).IsUnique();

        // Seed rows are inserted by migrations, not by normal application startup.
        model.Entity<Office>().HasData(
            new Office { Id = 1, Name = "Sweden Office", Country = "Sweden", CurrencyCode = "SEK" },
            new Office { Id = 2, Name = "USA Office", Country = "USA", CurrencyCode = "USD" },
            new Office { Id = 3, Name = "Germany Office", Country = "Germany", CurrencyCode = "EUR" },
            new Office { Id = 4, Name = "Turkey Office", Country = "Turkey", CurrencyCode = "TRY" });

        model.Entity<Brand>().HasData(
            new Brand { Id = 1, Name = "Lenovo" },
            new Brand { Id = 2, Name = "Apple" },
            new Brand { Id = 3, Name = "Asus" },
            new Brand { Id = 4, Name = "Samsung" },
            new Brand { Id = 5, Name = "HP" });

        model.Entity<AssetType>().HasData(
            new AssetType { Id = 1, Name = "Laptop", Category = AssetCategory.Computer },
            new AssetType { Id = 2, Name = "Desktop", Category = AssetCategory.Computer },
            new AssetType { Id = 3, Name = "Phone", Category = AssetCategory.Mobile },
            new AssetType { Id = 4, Name = "Tablet", Category = AssetCategory.Mobile },
            new AssetType { Id = 5, Name = "Printer", Category = AssetCategory.Office },
            new AssetType { Id = 6, Name = "Monitor", Category = AssetCategory.Office },
            new AssetType { Id = 7, Name = "Other", Category = AssetCategory.Office });
        

        var assets = SeedData.Assets();
        model.Entity<ComputerAsset>().HasData(assets.OfType<ComputerAsset>());
        model.Entity<MobileAsset>().HasData(assets.OfType<MobileAsset>());
        model.Entity<OfficeAsset>().HasData(assets.OfType<OfficeAsset>());
    }
}