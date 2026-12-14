using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.DataSeeding;

namespace MVC02
{
    public static class ProgramExtension
    {
        public static async Task<WebApplication> MigrateAndSeed(this WebApplication app)
        {
            //After build => container already created
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            if ((await dbContext.Database.GetAppliedMigrationsAsync()).Any())
            {
                await dbContext.Database.MigrateAsync(); // Update-Database
            }
            //Path
            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeeding.SeedAsync(dbContext, folderPath);
            return app;
        }
    }
}
