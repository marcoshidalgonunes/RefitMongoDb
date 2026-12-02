using Catalog.Domain.Models;

namespace Catalog.Services;

public interface IService<TEntity, TIdentifier>
    where TEntity : Entity<TIdentifier>
{
    IObservable<TEntity> CreateAsync(TEntity item);

    IObservable<bool> DeleteAsync(TIdentifier item);

    IObservable<List<TEntity>> GetAllAsync();

    IObservable<TEntity?> GetByIdAsync(TIdentifier id);

    IObservable<bool> UpdateAsync(TEntity itemIn);
}
