using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PropertyViewings.Domain.Interfaces;
using PropertyViewings.Infrastructure.Data;

namespace PropertyViewings.Infrastructure.Repositories;

public class GenericRepository<T, K> : IRepository<T, K> where T : class
{
    private readonly ApplicationDbContext _context;
    private readonly DbSet<T> _dbSet;

    public GenericRepository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> GetOneAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.FirstOrDefaultAsync(predicate);

    public IQueryable<T> GetQueryAsync()
        => _dbSet.AsNoTracking();

    public async Task AddAsync(T entity)
        => await _dbSet.AddAsync(entity);

    public Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(T entity)
    {
        _dbSet.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<int> CountAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.CountAsync(predicate);
}
