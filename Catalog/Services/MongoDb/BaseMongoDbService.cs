using Catalog.Domain.Models;
using Catalog.Repositories.MongoDb;
using System.Reactive.Linq;

namespace Catalog.Services.MongoDb;

public abstract class BaseMongoDbService<TEntity, TIdentifier> : IMongoDbService<TEntity, TIdentifier>
    where TEntity : Entity<TIdentifier>
{
    private readonly IMongoDbRepository<TEntity, TIdentifier> _repository;

    protected BaseMongoDbService(IMongoDbRepository<TEntity, TIdentifier> repository)
    {
        _repository = repository;
    }

    protected abstract IObservable<TEntity> GetValidatedEntity(TEntity entity);

    public IObservable<TEntity> CreateAsync(TEntity item) =>
        GetValidatedEntity(item)
            .SelectMany(validated => _repository.CreateAsync(validated));

    public IObservable<bool> DeleteAsync(TIdentifier id) =>
        GetByIdAsync(id).SelectMany(item =>
            item == null
                ? Observable.Return(false)
                : _repository.DeleteAsync(id));

    public IObservable<List<TEntity>> GetAllAsync() =>
        _repository.ReadAllAsync();

    public IObservable<List<TEntity>> GetByCriteriaAsync(string criteria, string search) =>
        _repository.ReadByCriteriaAsync(criteria, search);

    public IObservable<TEntity?> GetByIdAsync(TIdentifier id) =>
        _repository.ReadByIdAsync(id);

    public IObservable<bool> UpdateAsync(TEntity itemIn) =>
        GetByIdAsync(itemIn.Id).SelectMany(item =>
            item == null
                ? Observable.Return(false)
                : GetValidatedEntity(itemIn).SelectMany(validated => _repository.UpdateAsync(validated)));
}
