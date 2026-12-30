using Microsoft.EntityFrameworkCore;
using nexus_flow.Data;
using nexus_flow.DTOs.Users;
using nexus_flow.Entities;
using nexus_flow.Entities.Enums;
using nexus_flow.Exceptions;
using nexus_flow.Services.Interfaces;

namespace nexus_flow.Services;

public class UserService(AppDbContext context) : IUserService
{
    public async Task<TopUpResponse> TopUpAsync(Guid userId, TopUpRequest request, CancellationToken ct = default)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);

        if (user is null)
            throw new NotFoundException($"User with Id '{userId}' not found.");

        if (user.Role != UserRole.Customer)
            throw new BusinessRuleException("Credit balance top-up is only allowed for Customer accounts.");

        user.CreditBalance += request.Amount;

        await context.SaveChangesAsync(ct);

        return BuildTopUpResponse(user, request.Amount);
    }

    private static TopUpResponse BuildTopUpResponse(User user, decimal addedAmount)
    {
        return new TopUpResponse
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            AddedAmount = addedAmount,
            CurrentCreditBalance = user.CreditBalance
        };
    }
}
