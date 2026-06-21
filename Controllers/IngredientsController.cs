using Inventory.DTOs;
using Inventory.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IngredientsController : ControllerBase
{
    private readonly IInventoryService _service;

    public IngredientsController(IInventoryService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<IngredientResponseDto>> AddIngredient(AddIngredientDto dto)
    {
        var result = await _service.AddIngredientAsync(dto);
        return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<IngredientResponseDto>>> GetAll()
    {
        var result = await _service.GetAllIngredientsAsync();
        return Ok(result);
    }
}
