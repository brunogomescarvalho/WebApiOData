using System;
using WebApiOData.Extensions;

namespace WebApiOData
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Controllers + OData
            builder.Services.AddControllers();
            builder.Services.AddODataConfiguration();

            // Database
            builder.Services.AddSqliteConfiguration();

            // Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.MapControllers();

            app.RunSeed();

            app.Run();
        }
    }
}

