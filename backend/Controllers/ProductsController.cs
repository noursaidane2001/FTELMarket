
using FTELMarket.Models;
using FTELMarket.Infrastructure;
using FTELMarket.Infrastructure.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FTELMarket.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    // 1. Injection du DbContext
    private readonly FtelMarketDbContext _db;

    public ProductsController(FtelMarketDbContext db)
    {
        _db = db;
    }

    // 2. GET : récupérer tous les produits
    [HttpGet]
    public async Task<ActionResult<List<ProductResponse>>> GetAll()
    {
        var products = await _db.Products
            .AsNoTracking()
            .Select(p => new ProductResponse
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();

        return Ok(products);
    }

    // 3. POST : créer un produit
    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create(
        ProductRequest request)
    {
        // Vérifier que la catégorie existe
        var category = await _db.Categories
            .FindAsync(request.CategoryId);

        if (category is null)
        {
            return BadRequest(new
            {
                message = "La catégorie n'existe pas."
            });
        }

        // Créer une entité Product
        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Stock = request.Stock,
            CategoryId = category.Id,
            CreatedAt = DateTime.UtcNow
        };

        // Ajouter le produit à la base
        _db.Products.Add(product);

        // Enregistrer dans PostgreSQL
        await _db.SaveChangesAsync();

        // Construire la réponse API
        var response = new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            CategoryId = product.CategoryId,
            CategoryName = category.Name,
            CreatedAt = product.CreatedAt
        };

        return Created($"/api/products/{product.Id}", response);
    }

    // 4. PUT : modifier un produit
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductResponse>> Update(
        int id,
        ProductRequest request)
    {
        // Chercher le produit
        var product = await _db.Products.FindAsync(id);

        if (product is null)
        {
            return NotFound(new
            {
                message = "Produit introuvable."
            });
        }

        // Vérifier la catégorie
        var category = await _db.Categories
            .FindAsync(request.CategoryId);

        if (category is null)
        {
            return BadRequest(new
            {
                message = "La catégorie n'existe pas."
            });
        }

        // Modifier les propriétés
        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.Stock = request.Stock;
        product.CategoryId = category.Id;

        // Enregistrer les modifications
        await _db.SaveChangesAsync();

        var response = new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            CategoryId = product.CategoryId,
            CategoryName = category.Name,
            CreatedAt = product.CreatedAt
        };

        return Ok(response);
    }

    // 5. DELETE : supprimer un produit
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        // Chercher le produit
        var product = await _db.Products.FindAsync(id);

        if (product is null)
        {
            return NotFound(new
            {
                message = "Produit introuvable."
            });
        }

        // Supprimer le produit
        _db.Products.Remove(product);

        // Enregistrer la suppression
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
