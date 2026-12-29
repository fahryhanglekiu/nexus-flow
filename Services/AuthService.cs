using Microsoft.EntityFrameworkCore;
using nexus_flow.Data;
using nexus_flow.DTOs.Auth;
using nexus_flow.Entities;
using nexus_flow.Entities.Enums;
using nexus_flow.Exceptions;

namespace nexus_flow.Services;

public class AuthService(
    AppDbContext context, 
    ITokenService tokenService, 
    IConfiguration configuration) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var emailExist = await context.Users.AnyAsync(x => x.Email == normalizedEmail, cancellationToken);
        
        if(emailExist)
            throw new ConflictException("Email already exists");

        var user = new User()
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = UserRole.Customer,
            CreditBalance = 0
        };

        var (accessToken, expiresAt) = tokenService.GenerateAccessToken(user);
        AssignRefreshToken(user);
        
        context.Users.Add(user);
        await context.SaveChangesAsync(cancellationToken);
        
        return BuildAuthResponse(user, accessToken, expiresAt);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        
        var user = await context.Users.FirstOrDefaultAsync(x => x.Email == normalizedEmail, cancellationToken);
        
        if(user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password");
        
        var (accessToken, expiresAt) = tokenService.GenerateAccessToken(user);
        AssignRefreshToken(user);
        
        await context.SaveChangesAsync(cancellationToken);
        return BuildAuthResponse(user, accessToken, expiresAt);
    }

    public async Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        if(string.IsNullOrWhiteSpace(request.RefreshToken))
            throw new UnauthorizedAccessException("Refresh token is required");
        
        var user = await context.Users.FirstOrDefaultAsync(x => x.RefreshToken == request.RefreshToken, cancellationToken);
        
        if(user == null || user.RefreshTokenExpiry is null || user.RefreshTokenExpiry <= DateTime.UtcNow)
            throw new UnauthorizedAccessException("Invalid or expired refresh token");
        
        var (accessToken, expiresAt) = tokenService.GenerateAccessToken(user);
        AssignRefreshToken(user);
        
        await context.SaveChangesAsync(cancellationToken);
        
        return BuildAuthResponse(user, accessToken, expiresAt);
    }

    private void AssignRefreshToken(User user)
    {
        var refreshDays = configuration.GetValue("Jwt:RefreshTokenExpirationDays", 7);
        user.RefreshToken = tokenService.GenerateRefreshToken();
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(refreshDays);
    }

    private static AuthResponse BuildAuthResponse(User user, string accessToken, DateTime expiresAt)
    {
        return new AuthResponse()
        {
            AccessToken = accessToken,
            ExpiresAt = expiresAt,
            RefreshToken = user.RefreshToken!,
            User = new UserInfoDto()
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role.ToString()
            }
        };
    }
}