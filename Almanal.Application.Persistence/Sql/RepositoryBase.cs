namespace Almanal.Application.Persistence.Sql;

using Almanal.Application.Common.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Linq.Expressions;

// https://code-maze.com/async-generic-repository-pattern/
// https://blog.zhaytam.com/2019/03/14/generic-repository-pattern-csharp/
public abstract class RepositoryBase<T> : IRepository<T>, IUnitOnlyRepository<T> where T : class
{
    protected readonly AlmanalSqlContext context;

    protected RepositoryBase(AlmanalSqlContext context)
    {
        this.context = context;
    }

    public IQueryable<T> GetQueryable() => this.context.Set<T>().AsNoTracking();

    public IQueryable<T> FindByCondition(Expression<Func<T, bool>> filter)
    {
        return this.context.Set<T>().Where(filter).AsNoTracking();
    }

    public async Task Add(T model)
    {
        try
        {
            this.context.Set<T>().Add(model);
            await this.context.SaveChangesAsync();
        }
        catch (Exception e)
        {
            if (e.InnerException is PostgresException pe)
            {
                throw new PersistenceException(pe.Message, pe.SqlState);
            }

            throw;
        }
    }

    public async Task AddRange(ICollection<T> models)
    {
        this.context.Set<T>().AddRange(models);
        await this.context.SaveChangesAsync();
    }

    public async Task<int> Update(T model)
    {
        this.context.Set<T>().Update(model);
        return await this.context.SaveChangesAsync();
    }

    public async Task<int> Update(ICollection<T> models)
    {
        this.context.Set<T>().UpdateRange(models);
        return await this.context.SaveChangesAsync();
    }

    // https://entityframework.net/update-without-loading
    public async Task<int> Update(Expression<Func<T, bool>> filter, Expression<Func<T, T>> update)
    {
        return await this.context.Set<T>().Where(filter).UpdateFromQueryAsync(update);
    }

    public async Task<int> Delete(Expression<Func<T, bool>> filter)
    {
        return await this.context.Set<T>().Where(filter).DeleteFromQueryAsync();
    }

    public async Task DeleteRange(ICollection<T> models)
    {
        this.context.Set<T>().RemoveRange(models);
        await this.context.SaveChangesAsync();
    }

    public async Task Delete(T model)
    {
        this.context.Set<T>().Remove(model);
        await this.context.SaveChangesAsync();
    }

    public void AddOnly(T model)
    {
        this.context.Set<T>().Add(model);
    }

    public void AddOnlyRange(ICollection<T> models)
    {
        this.context.Set<T>().AddRange(models);
    }

    public void UpdateOnly(T model)
    {
        this.context.Set<T>().Update(model);
    }

    public void UpdateOnlyRange(ICollection<T> models)
    {
        this.context.Set<T>().UpdateRange(models);
    }

    public void DeleteOnly(T model)
    {
        this.context.Set<T>().Remove(model);
    }

    public void DeleteOnlyRange(ICollection<T> models)
    {
        this.context.Set<T>().RemoveRange(models);
    }
}