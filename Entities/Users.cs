using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace nexus_flow.Entities;

public class Users
{
    [Key]
    public Guid Id { get; set; }
    
    [Required]
    public string Email { get; set; }
    
}