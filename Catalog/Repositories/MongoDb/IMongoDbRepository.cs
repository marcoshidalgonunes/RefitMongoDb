using Catalog.Domain.Models;

namespace Catalog.Repositories.MongoDb;

public interface IMongoDbRepository<TEntity, TIdentifier> : IRepository<TEntity, TIdentifier>
    where TEntity : Entity<TIdentifier>
{
    IObservable<List<TEntity>> ReadByCriteriaAsync(string criteria, string search);
}
