// ============================================================
//  AppDbContext.cs  —  Data/AppDbContext.cs
//  The "bridge" between C# and SQL Server.
//  EF Core uses this to generate and run SQL queries.
// ============================================================

using Microsoft.EntityFrameworkCore;
using InventoryManager.Models;

namespace InventoryManager.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // This creates the "Products" table
        public DbSet<Product> Products { get; set; }

        // Seed data — these 4 rows are inserted on first run
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Wireless Keyboard", Category = "Electronics", Price = 49.99m,  StockQuantity = 50,  Description = "Compact wireless keyboard with USB receiver", CreatedAt = new DateTime(2025, 1, 1) },
                new Product { Id = 2, Name = "Office Chair",      Category = "Furniture",   Price = 199.00m, StockQuantity = 15,  Description = "Ergonomic chair with lumbar support",          CreatedAt = new DateTime(2025, 1, 2) },
                new Product { Id = 3, Name = "Water Bottle",      Category = "Lifestyle",   Price = 14.99m,  StockQuantity = 120, Description = "Stainless steel insulated bottle 1L",          CreatedAt = new DateTime(2025, 1, 3) },
                new Product { Id = 4, Name = "USB-C Hub",         Category = "Electronics", Price = 34.95m,  StockQuantity = 8,   Description = "7-in-1 hub with HDMI and SD card slot",        CreatedAt = new DateTime(2025, 1, 4) }
            );
        }
    }
}
