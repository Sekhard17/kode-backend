using Kode.Domain.Entities;
using Kode.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Kode.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<KodeDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<KodeDbContext>>();

        try
        {
            // Ensure database is created
            await context.Database.MigrateAsync();

            // Seed admin user
            if (!await context.Users.AnyAsync(u => u.Role == Role.SuperAdmin))
            {
                var admin = new User
                {
                    Email = "superadmin@kode.cl",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!", 12),
                    FirstName = "Super",
                    LastName = "Admin",
                    Role = Role.SuperAdmin,
                    IsActive = true
                };
                context.Users.Add(admin);
                logger.LogInformation("Created SuperAdmin user: superadmin@kode.cl");
            }

            // Update existing admin@kode.cl to SuperAdmin
            var existingAdmin = await context.Users.FirstOrDefaultAsync(u => u.Email == "admin@kode.cl");
            if (existingAdmin != null && existingAdmin.Role != Role.SuperAdmin)
            {
                existingAdmin.Role = Role.SuperAdmin;
                logger.LogInformation("Updated admin@kode.cl role to SuperAdmin");
            }

            // Seed categories
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new() { Name = "Hoodies", Slug = "hoodies", Description = "Polerones premium KØDE", DisplayOrder = 1 },
                    new() { Name = "T-Shirts", Slug = "t-shirts", Description = "Poleras premium KØDE", DisplayOrder = 2 },
                    new() { Name = "Sweatpants", Slug = "sweatpants", Description = "Pantalones premium KØDE", DisplayOrder = 3 }
                };
                context.Categories.AddRange(categories);
                logger.LogInformation("Seeded {Count} categories", categories.Count);
            }

            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error seeding database");
            throw;
        }
    }
}
