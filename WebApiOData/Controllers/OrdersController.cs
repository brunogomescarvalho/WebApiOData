using Domain;
using Infra;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;

namespace WebApiOData.Controllers
{
    public class OrdersController : BaseODataController<Order>
    {
        public OrdersController(AppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
