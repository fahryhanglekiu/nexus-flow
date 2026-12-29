using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using nexus_flow.DTOs.Warehouses;
using nexus_flow.Services.Interfaces;

namespace nexus_flow.Controllers
{
    [ApiController]
    [Route("api/warehouses")]
    public class WarehouseController(IWarehouseService warehouseService) : ControllerBase
    {
        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<WarehouseResponse>> Create([FromBody] CreateWarehouseRequest request, CancellationToken ct)
        {
            var response = await warehouseService.CreateAsync(request, ct);
            return StatusCode(StatusCodes.Status201Created, response);
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<List<WarehouseResponse>>> GetAll(CancellationToken ct)
        {
            var response = await warehouseService.GetAllAsync(ct);
            return Ok(response);
        }
    }
}
