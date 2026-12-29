using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using nexus_flow.DTOs.Products;
using nexus_flow.Services.Interfaces;

namespace nexus_flow.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductsController(IProductService productService) : ControllerBase
    {
        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<ProductResponse>> Create([FromBody] CreateProductRequest request, CancellationToken ct)
        {
            var response = await productService.CreateAsync(request, ct);
            return StatusCode(StatusCodes.Status201Created, response);
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<List<ProductResponse>>> GetAll(CancellationToken ct)
        {
            var response = await productService.GetAllAsync(ct);
            return Ok(response);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            await productService.SoftDeleteAsync(id, ct);
            return NoContent();
        }
    }
}
