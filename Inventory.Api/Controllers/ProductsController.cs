using Inventory.Api.DTOs;
using Inventory.Domain;
using Inventory.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IInventoryService _service;

    public ProductsController(IInventoryService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _service.GetAllAsync();
        return Ok(products.Select(ToResponse));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var product = await _service.GetByIdAsync(id);
        if (product == null) return NotFound();

        return Ok(ToResponse(product));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductRequest request)
    {
        try
        {
            var product = new Product(
                Guid.NewGuid(),
                request.Name,
                request.Price,
                request.Quantity);

            var created = await _service.AddAsync(product);

            return CreatedAtAction(nameof(GetById),
                new { id = created.Id },
                ToResponse(created));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}/price")]
    public async Task<IActionResult> UpdatePrice(Guid id, UpdatePriceRequest request)
    {
        var updated = await _service.UpdatePriceAsync(id, request.Price);
        if (updated == null) return NotFound();

        return Ok(ToResponse(updated));
    }

    [HttpPut("{id}/quantity")]
    public async Task<IActionResult> UpdateQuantity(Guid id, UpdateQuantityRequest request)
    {
        var updated = await _service.UpdateQuantityAsync(id, request.Quantity);
        if (updated == null) return NotFound();

        return Ok(ToResponse(updated));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();

        return NoContent();
    }

    private static ProductResponse ToResponse(Product p) =>
        new()
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Quantity = p.Quantity
        };
}
