using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace nexus_flow.Entities;

[Index(nameof(Email), IsUnique = true)]
public class Users
{
    [Key]
    public Guid Id { get; set; }
    
    [Required]
    public string Email { get; set; }

    [Required]
    public string FullName { get; set; }
    
    public string PasswordHash { get; set; }

    [Required]
    public string Role { get; set; }

    [Required]
    public decimal CreditBalance { get; set; }

    public string? RefreshToken { get; set; }
}