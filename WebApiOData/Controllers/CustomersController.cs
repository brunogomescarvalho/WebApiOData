using Domain;
using Infra;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.AspNetCore.OData.Results;
using System;
using System.Linq;

namespace WebApiOData.Controllers;

public class CustomersController : BaseODataController<Customer>
{
    public CustomersController(AppDbContext dbContext) : base(dbContext)
    {
    }
}
