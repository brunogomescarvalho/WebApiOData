using Domain;
using Infra;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;

namespace WebApiOData.Controllers;

public abstract class BaseODataController<TEntity> : ODataController
    where TEntity : EntityBase<TEntity>
{
    protected readonly AppDbContext Context;

    protected BaseODataController(AppDbContext context)
    {
        Context = context;
    }

    protected virtual IQueryable<TEntity> Query()
        => Context.Set<TEntity>();

    [EnableQuery]
    public virtual IQueryable<TEntity> Get()
        => Query();

    [EnableQuery]
    public virtual SingleResult<TEntity> Get(Guid key)
    {
        return SingleResult.Create(
            Query().Where(e => e.Id == key)
        );
    }
}
