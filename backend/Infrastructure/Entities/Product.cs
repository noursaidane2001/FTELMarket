namespace FTELMarket.Infrastructure.Entities;
 
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }        // facultative -> nullable
    public decimal Price { get; set; }              // decimal : argent
    public int Stock { get; set; }
    public DateTime CreatedAt { get; set; }         // stockée en UTC
 
    // Un produit appartient à UNE seule catégorie
    public int CategoryId { get; set; }             // clé étrangère
    public Category Category { get; set; } = null!;
}