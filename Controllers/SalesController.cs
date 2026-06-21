using Inventory.DTOs;
using Inventory.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly IInventoryService _service;

    public SalesController(IInventoryService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<SaleResponseDto>> RecordSale(RecordSaleDto dto)
    {
        try
        {
            var result = await _service.RecordSaleAsync(dto);
            return CreatedAtAction(nameof(GetProfitReport), result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("profit-report")]
    public async Task<ActionResult<ProfitReportDto>> GetProfitReport()
    {
        var report = await _service.GetProfitReportAsync();
        return Ok(report);
    }
}
