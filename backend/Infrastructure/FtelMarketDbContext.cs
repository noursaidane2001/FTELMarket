using FTELMarket.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
 
namespace FTELMarket.Infrastructure;
 
public class FtelMarketDbContext : DbContext
{
    // Constructeur OBLIGATOIRE : ASP.NET y injecte la configuration (connection string...)
    public FtelMarketDbContext(DbContextOptions<FtelMarketDbContext> options) : base(options)
    {
    }
 
    // Déclaration des tables
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
 
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Charge automatiquement CategoryConfiguration, ProductConfiguration...
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FtelMarketDbContext).Assembly);
    }
}