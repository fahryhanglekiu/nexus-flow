namespace nexus_flow.DTOs.Users;

public record TopUpResponse
{
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal AddedAmount { get; set; }
    public decimal CurrentCreditBalance { get; set; }
}
