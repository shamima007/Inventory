using Inventory.DTOs;
using Inventory.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IInventoryService _service;

    public ProductsController(IInventoryService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponseDto>> AddProduct(AddProductDto dto)
    {
        try
        {
            var result = await _service.AddProductAsync(dto);
            return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetAll()
    {
        var result = await _service.GetAllProductsAsync();
        return Ok(result);
    }
}
