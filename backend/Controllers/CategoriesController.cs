using FTELMarket.Models;
using Microsoft.AspNetCore.Mvc;
namespace FTELMarket.Controllers;
[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
 [HttpGet]
 public ActionResult<List<CategoryResponse>> GetAll() => Ok(new List<CategoryResponse>
 {
 new() { Id = 1, Name = "PlayStation 5" },
 new() { Id = 2, Name = "Nintendo Switch" },
 new() { Id = 3, Name = "Xbox Series X" },
 new() { Id = 4, Name = "PC" },
 });
}
