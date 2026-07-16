using System.Linq.Expressions;

namespace PropertyViewings.Domain.Interfaces;

public interface IRepository<T, K> where T : class
{
    Task<T?> GetOneAsync(Expression<Func<T, bool>> predicate);
    IQueryable<T> GetQueryAsync();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task<int> CountAsync(Expression<Func<T, bool>> predicate);
}
