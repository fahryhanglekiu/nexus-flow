using nexus_flow.DTOs.Users;

namespace nexus_flow.Services.Interfaces;

public interface IUserService
{
    Task<TopUpResponse> TopUpAsync(Guid userId, TopUpRequest request, CancellationToken ct = default);
}
