
using Domain;
using Microsoft.AspNetCore.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;

namespace WebApiOData.Extensions
{
    public static class ODataConfiguration
    {
        public static void AddODataConfiguration(this IServiceCollection services)
        {
            services.AddControllers()
                .AddOData(options =>
                    options
                        .Select()
                        .Filter()
                        .OrderBy()
                        .Expand()
                        .Count()
                        .SetMaxTop(100)
                        .AddRouteComponents("odata", GetEdmModel()));
        }

        private static IEdmModel GetEdmModel()
        {
            var modelBuilder = new ODataConventionModelBuilder();

            modelBuilder.EnableLowerCamelCase();

            modelBuilder.EntitySet<Customer>("Customers");
            modelBuilder.EntitySet<Order>("Orders");
            modelBuilder.EntitySet<Product>("Products");

            return modelBuilder.GetEdmModel();
        }
    }
}

