using Domain;
using Infra;

namespace WebApiOData.Controllers
{
    public class ProductsController : BaseODataController<Product>
    {
        public ProductsController(AppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
