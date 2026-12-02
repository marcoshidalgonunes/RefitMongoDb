using System.Text.RegularExpressions;
using Catalog.Domain.Models;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Reactive.Linq;

namespace Catalog.Repositories.MongoDb;

public abstract class BaseMongoDbRepository<TEntity, TIdentifier> : IMongoDbRepository<TEntity, TIdentifier>
    where TEntity : Entity<TIdentifier>
{
    private readonly IMongoCollection<TEntity> _collection;

    protected BaseMongoDbRepository(IMongoDbSettings settings)
    {
        var client = new MongoClient(settings.ConnectionString);
        var database = client.GetDatabase(settings.DatabaseName);

        _collection = database.GetCollection<TEntity>(settings.CollectionName);
    }

    public IObservable<TEntity> CreateAsync(TEntity item) =>
        Observable.FromAsync(async cancellationToken =>
        {
            await _collection.InsertOneAsync(item, new InsertOneOptions(), cancellationToken);
            return item;
        });

    public IObservable<List<TEntity>> ReadAllAsync() =>
        Observable.FromAsync(async cancellationToken =>
        {
            var items = await _collection.FindAsync(item => true, cancellationToken: cancellationToken);
            return items.ToList(cancellationToken);
        });

    public IObservable<List<TEntity>> ReadByCriteriaAsync(string criteria, string search) =>
        Observable.FromAsync(async cancellationToken =>
        {
            var queryExpr = new BsonRegularExpression(new Regex(search, RegexOptions.IgnoreCase));
            var builder = Builders<TEntity>.Filter;
            var filter = builder.Regex(criteria, queryExpr);
            var items = await _collection.Find(filter).ToListAsync(cancellationToken);
            return items.ToList();
        });

    public IObservable<TEntity?> ReadByIdAsync(TIdentifier id) =>
        Observable.FromAsync(async cancellationToken =>
        {
            using var items = await _collection.FindAsync(item => item.Id!.Equals(id), cancellationToken: cancellationToken);
            return await items.FirstOrDefaultAsync(cancellationToken);
        });

    public IObservable<bool> UpdateAsync(TEntity itemIn) =>
        Observable.FromAsync(async cancellationToken =>
        {
            var result = await _collection.ReplaceOneAsync(
                item => item.Id!.Equals(itemIn.Id),
                itemIn,
                cancellationToken: cancellationToken);
            return result.ModifiedCount > 0;
        });

    public IObservable<bool> DeleteAsync(TIdentifier id) =>
        Observable.FromAsync(async cancellationToken =>
        {
            var result = await _collection.DeleteOneAsync(item => item.Id!.Equals(id), cancellationToken);
            return result.DeletedCount > 0;
        });
}
