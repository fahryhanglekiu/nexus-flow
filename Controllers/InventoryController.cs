using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using nexus_flow.DTOs.Inventory;
using nexus_flow.Services.Interfaces;

namespace nexus_flow.Controllers;

[ApiController]
[Route("api/inventory")]
public class InventoryController(IInventoryService inventoryService) : ControllerBase
{
    [HttpPost("restock")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<WarehouseStockResponse>> Restock(
        [FromBody] RestockRequest request,
        CancellationToken ct)
    {
        var response = await inventoryService.RestockAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpGet("low-stock")]
    [Authorize(Policy = "WarehouseStaffOrAdmin")]
    public async Task<ActionResult<List<WarehouseStockResponse>>> GetLowStock(CancellationToken ct)
    {
        var response = await inventoryService.GetLowStockAsync(ct);
        return Ok(response);
    }
}
