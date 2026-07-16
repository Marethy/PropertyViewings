namespace PropertyViewings.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<T, K> GetRepository<T, K>() where T : class;
    Task SaveChangesAsync();
}
