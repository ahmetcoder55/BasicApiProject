using BasicApiProject.Data;
using BasicApiProject.Dtos;
using BasicApiProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BasicApiProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly BasicApiContext _context;

    public ProductsController(BasicApiContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductReadDto>>> GetProducts()
    {
        var products = await _context.Products
            .Select(p => new ProductReadDto(p.Id, p.Name, p.Price, p.Stock))
            .ToListAsync();

        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductReadDto>> GetProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();

        var dto = new ProductReadDto(product.Id, product.Name, product.Price, product.Stock);
        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<ProductReadDto>> CreateProduct(ProductCreateDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            Stock = dto.Stock
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var readDto = new ProductReadDto(product.Id, product.Name, product.Price, product.Stock);
        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, readDto);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, ProductCreateDto dto)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound(new { Message = $"{id} ID'li ürün bulunamadı." });
        }

        product.Name = dto.Name;
        product.Price = dto.Price;
        product.Stock = dto.Stock;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ProductExists(id)) return NotFound();
            throw;
        }

        return NoContent(); // HTTP 204: İşlem başarılı ama geriye içerik dönülmüyor
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound(new { Message = $"{id} ID'li ürün bulunamadı." });
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return NoContent(); // HTTP 204: Başarıyla silindi
    }

    private bool ProductExists(int id)
    {
        return _context.Products.Any(e => e.Id == id);
    }
    
}