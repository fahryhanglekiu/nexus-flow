namespace nexus_flow.DTOs.Auth;

public record RefreshTokenRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}