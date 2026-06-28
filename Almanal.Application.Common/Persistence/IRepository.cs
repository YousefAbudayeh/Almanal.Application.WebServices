namespace Almanal.Application.Common.Persistence;

using System.Linq.Expressions;

public interface IRepository<T>
{
    IQueryable<T> GetQueryable();

    IQueryable<T> FindByCondition(Expression<Func<T, bool>> filter);

    Task Add(T model);

    Task AddRange(ICollection<T> models);

    Task<int> Update(T model);

    Task<int> Update(Expression<Func<T, bool>> filter, Expression<Func<T, T>> update);

    Task<int> Update(ICollection<T> models);

    Task Delete(T model);

    Task DeleteRange(ICollection<T> models);

    Task<int> Delete(Expression<Func<T, bool>> filter);
}