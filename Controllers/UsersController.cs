using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using nexus_flow.DTOs.Users;
using nexus_flow.Services.Interfaces;

namespace nexus_flow.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController(IUserService userService) : ControllerBase
{
    [HttpPost("{id:guid}/topup")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<TopUpResponse>> TopUp(
        Guid id,
        [FromBody] TopUpRequest request,
        CancellationToken ct)
    {
        var response = await userService.TopUpAsync(id, request, ct);
        return Ok(response);
    }
}
