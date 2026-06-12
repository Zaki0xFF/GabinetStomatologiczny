using GabinetStomatologiczny.Models;
using GabinetStomatologiczny.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace GabinetStomatologiczny.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAdminAsync(GabinetContext context, IPasswordService passwordService, IConfiguration configuration)
        {
            await context.Database.MigrateAsync();

            var adminUsername = configuration["SeedAdmin:Username"] ?? "admin";
            var adminPassword = configuration["SeedAdmin:Password"] ?? "admin";

            var admin = await context.AppUsers.FirstOrDefaultAsync(u => u.Role == AppRole.Admin);

            if (admin is null)
            {
                admin = new AppUser
                {
                    Username = adminUsername,
                    PasswordHash = passwordService.HashPassword(adminPassword),
                    Role = AppRole.Admin
                };

                context.AppUsers.Add(admin);
            }
            else
            {
                admin.Username = adminUsername;
                admin.PasswordHash = passwordService.HashPassword(adminPassword);
                admin.PacjentId = null;
                admin.LekarzId = null;
            }
            await context.SaveChangesAsync();
        }
    }
}
