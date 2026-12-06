namespace FitnessClub.Api.Repositories;

public abstract class MongoRepository<T> : IRepository<T> where T : class, IEntity
{
    protected readonly IMongoCollection<T> Collection;

    protected MongoRepository(IMongoClient client, IOptions<MongoDbSettings> settings, string collectionName)
        => Collection = client.GetDatabase(settings.Value.DatabaseName).GetCollection<T>(collectionName);

    public async Task<List<T>> GetAllAsync() => await Collection.Find(_ => true).ToListAsync();

    public async Task<T?> GetByIdAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return null;
        return await Collection.Find(Builders<T>.Filter.Eq(x => x.Id, id)).FirstOrDefaultAsync();
    }

    public Task CreateAsync(T entity) => Collection.InsertOneAsync(entity);

    public async Task<bool> UpdateAsync(T entity)
    {
        var r = await Collection.ReplaceOneAsync(Builders<T>.Filter.Eq(x => x.Id, entity.Id), entity);
        return r.MatchedCount > 0;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return false;
        var r = await Collection.DeleteOneAsync(Builders<T>.Filter.Eq(x => x.Id, id));
        return r.DeletedCount > 0;
    }
}
