using Infra;

namespace WebApiOData.Extensions
{
    public static class SeedDb
    {
        public static void RunSeed(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            Seed.RunSeed(context);
        }
    }
}

