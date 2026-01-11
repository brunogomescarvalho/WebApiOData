using Infra;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace WebApiOData.Extensions
{
    public static class DbContextConfiguration
    {
        public static void AddSqliteConfiguration(this IServiceCollection services)
        {
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlite(connection);
            });
        }
    }
}

