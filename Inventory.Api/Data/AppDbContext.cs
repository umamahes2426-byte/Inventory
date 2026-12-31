
using Inventory.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
    public DbSet<Product> Products => Set<Product>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Purchase> Purchases => Set<Purchase>();

    public DbSet<Sale> Sales => Set<Sale>();

    public DbSet<InventoryRecord> InventoryRecords => Set<InventoryRecord>();
}
