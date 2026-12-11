using FTELMarket.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
 
namespace FTELMarket.Infrastructure.Configurations;
 
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);
 
        builder.Property(p => p.Description)
            .HasMaxLength(1000);
 
        // decimal(18,2) : 18 chiffres au total dont 2 après la virgule
        builder.Property(p => p.Price)
            .HasPrecision(18, 2);
 
        // SQL Server rend les dates avec Kind = Unspecified. On force UTC à la lecture
        // pour que le JSON se termine par "Z" (le front refuse une date sans "Z").
        builder.Property(p => p.CreatedAt)
            .IsRequired()
            .HasConversion(
                v => v,
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
 
        // 1 catégorie -> N produits ; on interdit de supprimer une catégorie utilisée
        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}