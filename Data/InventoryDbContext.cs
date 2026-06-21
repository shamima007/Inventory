using Inventory.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Data;

public class InventoryDbContext : DbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options) { }

    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<Sale> Sales => Set<Sale>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Recipe>()
            .HasKey(r => new { r.ProductId, r.IngredientId });

        modelBuilder.Entity<Recipe>()
            .HasOne(r => r.Product)
            .WithMany(p => p.Recipes)
            .HasForeignKey(r => r.ProductId);

        modelBuilder.Entity<Recipe>()
            .HasOne(r => r.Ingredient)
            .WithMany(i => i.Recipes)
            .HasForeignKey(r => r.IngredientId);

        modelBuilder.Entity<Sale>()
            .HasOne(s => s.Product)
            .WithMany(p => p.Sales)
            .HasForeignKey(s => s.ProductId);

        modelBuilder.Entity<Ingredient>().Property(i => i.BuyingPrice).HasPrecision(18, 2);
        modelBuilder.Entity<Ingredient>().Property(i => i.Quantity).HasPrecision(18, 4);
        modelBuilder.Entity<Product>().Property(p => p.SellPrice).HasPrecision(18, 2);
        modelBuilder.Entity<Product>().Property(p => p.MarketingCost).HasPrecision(18, 2);
        modelBuilder.Entity<Recipe>().Property(r => r.Amount).HasPrecision(18, 4);
        modelBuilder.Entity<Sale>().Property(s => s.TotalRevenue).HasPrecision(18, 2);
        modelBuilder.Entity<Sale>().Property(s => s.TotalCost).HasPrecision(18, 2);
        modelBuilder.Entity<Sale>().Property(s => s.Profit).HasPrecision(18, 2);
    }
}
