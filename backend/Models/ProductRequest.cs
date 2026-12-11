using System.ComponentModel.DataAnnotations;
namespace FTELMarket.Models;
// Ce que le front ENVOIE (POST et PUT). Pas d'Id ni de createdAt : c'est le serveur qui décide.
public class ProductRequest
{
 [Required(ErrorMessage = "Le nom est obligatoire.")]
 [StringLength(200, MinimumLength = 1, ErrorMessage = "Le nom doit faire entre 1 et 200 caractères.")]
 public string Name { get; set; } = string.Empty;
 [StringLength(1000, ErrorMessage = "La description ne peut pas dépasser 1000 caractères.")]
 public string? Description { get; set; }
 [Range(0.01, 1000000, ErrorMessage = "Le prix doit être compris entre 0,01 et 1 000 000.")]
 public decimal Price { get; set; }
 [Range(0, int.MaxValue, ErrorMessage = "Le stock ne peut pas être négatif.")]
 public int Stock { get; set; }
 [Range(1, int.MaxValue, ErrorMessage = "La catégorie est obligatoire.")]
 public int CategoryId { get; set; }
}