using FTELMarket.Models;
using Microsoft.AspNetCore.Mvc;
namespace FTELMarket.Controllers;
[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
 // Données en mémoire : disparaissent au redémarrage (c'est le but de l'étape 7+)
 private static readonly Dictionary<int, string> CategoryNames = new()
 {
 [1] = "PlayStation 5", [2] = "Nintendo Switch", [3] = "Xbox Series X", [4] = "PC",
 };
 private static readonly List<ProductResponse> Products = new()
 {
new()
        {
            Id = 1,
            Name = "The Last of Us Part II",
            Description = "Boîte et notice, disque sans rayure.",
            Price = 19.9m,
            Stock = 3,
            CategoryId = 1,
            CategoryName = "PlayStation 5",
            CreatedAt = new DateTime(2026, 9, 2, 9, 15, 0, DateTimeKind.Utc)
        },
        new()
        {
            Id = 2,
            Name = "Gran Turismo 7",
            Description = null,
            Price = 29.9m,
            Stock = 1,
            CategoryId = 1,
            CategoryName = "PlayStation 5",
            CreatedAt = new DateTime(2026, 9, 5, 14, 30, 0, DateTimeKind.Utc)
        },
        new()
        {
            Id = 3,
            Name = "The Legend of Zelda: Tears of the Kingdom",
            Description = "Cartouche seule.",
            Price = 39.9m,
            Stock = 2,
            CategoryId = 2,
            CategoryName = "Nintendo Switch",
            CreatedAt = new DateTime(2026, 9, 8, 10, 0, 0, DateTimeKind.Utc)
        },
        new()
        {
            Id = 4,
            Name = "Mario Kart 8 Deluxe",
            Description = "Complet, très bon état.",
            Price = 34.9m,
            Stock = 5,
            CategoryId = 2,
            CategoryName = "Nintendo Switch",
            CreatedAt = new DateTime(2026, 9, 10, 16, 45, 0, DateTimeKind.Utc)
        },
        new()
        {
            Id = 5,
            Name = "Halo Infinite",
            Description = null,
            Price = 14.9m,
            Stock = 4,
            CategoryId = 3,
            CategoryName = "Xbox Series X",
            CreatedAt = new DateTime(2026, 9, 12, 11, 20, 0, DateTimeKind.Utc)
        },
        new()
        {
            Id = 6,
            Name = "Forza Horizon 5",
            Description = "Édition standard.",
            Price = 24.9m,
            Stock = 0,
            CategoryId = 3,
            CategoryName = "Xbox Series X",
            CreatedAt = new DateTime(2026, 9, 15, 8, 5, 0, DateTimeKind.Utc)
        },
        new()
        {
            Id = 7,
            Name = "Baldur’s Gate 3",
            Description = "Clé physique, coffret collector.",
            Price = 44.9m,
            Stock = 1,
            CategoryId = 4,
            CategoryName = "PC",
            CreatedAt = new DateTime(2026, 9, 18, 17, 40, 0, DateTimeKind.Utc)
        },
        new()
        {
            Id = 8,
            Name = "Hades",
            Description = null,
            Price = 9.9m,
            Stock = 6,
            CategoryId = 4,
            CategoryName = "PC",
            CreatedAt = new DateTime(2026, 9, 21, 13, 10, 0, DateTimeKind.Utc)
        }
 };
 private static int _nextId = 3;
 [HttpGet]
 public ActionResult<List<ProductResponse>> GetAll() => Ok(Products);
 [HttpPost]
 public ActionResult<ProductResponse> Create(ProductRequest request)
 {
 if (!CategoryNames.TryGetValue(request.CategoryId, out var categoryName))
 return BadRequest(new { message = "La catégorie n'existe pas." });
 var product = new ProductResponse
 {
 Id = _nextId++, Name = request.Name, Description = request.Description,
 Price = request.Price, Stock = request.Stock, CategoryId = request.CategoryId,
 CategoryName = categoryName, CreatedAt = DateTime.UtcNow,
 };
 Products.Add(product);
 return Created($"/api/products/{product.Id}", product);
 }
 [HttpPut("{id:int}")]
 public ActionResult<ProductResponse> Update(int id, ProductRequest request)
 {
 var product = Products.FirstOrDefault(p => p.Id == id);
 if (product is null) return NotFound(new { message = "Produit introuvable." });
 if (!CategoryNames.TryGetValue(request.CategoryId, out var categoryName))
 return BadRequest(new { message = "La catégorie n'existe pas." });
 product.Name = request.Name;
 product.Description = request.Description;
 product.Price = request.Price;
 product.Stock = request.Stock;
 product.CategoryId = request.CategoryId;
 product.CategoryName = categoryName;
 return Ok(product);
 }
 [HttpDelete("{id:int}")]
 public IActionResult Delete(int id)
 {
 var product = Products.FirstOrDefault(p => p.Id == id);
 if (product is null) return NotFound(new { message = "Produit introuvable." });
 Products.Remove(product);
 return NoContent();
 }
}