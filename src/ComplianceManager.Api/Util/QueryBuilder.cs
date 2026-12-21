using ComplianceManager.Api.Models;
using Microsoft.EntityFrameworkCore;

public class QueryBuilder<T> where T : class
{
    protected IQueryable<T> _query = null!;


    public QueryBuilder(DbSet<T> dbSet)
    {
        _query = dbSet.Where(o => true);
    }

    public IQueryable<T> Build()
    {
        return _query;
    }
}
