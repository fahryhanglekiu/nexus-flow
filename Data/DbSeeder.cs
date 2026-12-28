using Microsoft.EntityFrameworkCore;
using nexus_flow.Entities;
using nexus_flow.Entities.Enums;

namespace nexus_flow.Data;

public class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (!await context.Users.AnyAsync(x => x.Role == UserRole.Admin))
        {
            context.Users.Add(new User()
            {
                FullName = "System Admin",
                Email = "admin@nexusflow.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = UserRole.Admin,
                CreditBalance = 0m
            });
        }

        if (!await context.Users.AnyAsync(x => x.Role == UserRole.WarehouseStaff))
        {
            context.Users.Add(new User()
            {
                FullName = "Warehouse Staff",
                Email = "staff@nexusflow.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("staff123"),
                Role = UserRole.WarehouseStaff,
                CreditBalance = 0m
            });
        }
        
        await context.SaveChangesAsync();
    }
}