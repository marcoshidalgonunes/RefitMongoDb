using Catalog.Domain.Models;

namespace Catalog.Repositories;

public interface IRepository<TEntity, TIdentifier>
    where TEntity : Entity<TIdentifier>
{
    IObservable<TEntity> CreateAsync(TEntity item);

    IObservable<List<TEntity>> ReadAllAsync();

    IObservable<TEntity?> ReadByIdAsync(TIdentifier id);

    IObservable<bool> UpdateAsync(TEntity itemIn);

    IObservable<bool> DeleteAsync(TIdentifier id);
}
