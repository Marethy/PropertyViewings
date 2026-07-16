using PropertyViewings.Domain.Interfaces;
using PropertyViewings.Infrastructure.Data;
using PropertyViewings.Infrastructure.Repositories;

namespace PropertyViewings.Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private readonly Dictionary<string, object> _repositories = new();

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IRepository<T, K> GetRepository<T, K>() where T : class
    {
        var key = typeof(T).Name;
        if (!_repositories.TryGetValue(key, out var repo))
        {
            repo = new GenericRepository<T, K>(_context);
            _repositories[key] = repo;
        }
        return (IRepository<T, K>)repo;
    }

    public async Task SaveChangesAsync()
        => await _context.SaveChangesAsync();

    public void Dispose()
        => _context.Dispose();
}
