using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using WebAPI_Test.Data;
using WebAPI_Test.Models;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;
    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Authorize] 
    public async Task<ActionResult<IEnumerable<object>>> GetProducts()
    {
        var products = await _context.Products
            .Include(p => p.Category)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Price,
                p.Stock,
                CategoryName = p.Category.Name
            })
            .ToListAsync();

        return Ok(products);
    }

    [HttpPost("ByCategory")]
    [Authorize] // Optional JWT
    public async Task<ActionResult<IEnumerable<object>>> GetProductsByCategory([FromBody] ProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CategoryName) || request.CategoryName.Length > 99)
        {
            return BadRequest("CategoryName is required and must be ≤ 99 characters.");
        }

        var products = await _context.Products
              .Include(p => p.Category)
              .Where(p => p.Category.Name.Contains(request.CategoryName))
              .Select(p => new
              {
                  p.Id,
                  p.Name,
                  p.Price,
                  p.Stock,
                  CategoryName = p.Category.Name
              })
              .ToListAsync();

        return Ok(products);
    }
}
