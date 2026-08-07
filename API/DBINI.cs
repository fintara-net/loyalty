namespace Rara.Loyalty.API;

using Rara.Loyalty.Infra.Persistence;
using Rara.Loyalty.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Rara.Loyalty.Infra.Identity;

public static class DbInitializerExtensions
{
    public static async Task InitialiseDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // await db.Database.MigrateAsync();

        await DbInitializer.SeedAsync(db, userManager);
    }
}
