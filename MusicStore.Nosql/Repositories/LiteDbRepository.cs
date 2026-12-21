using LiteDB;
using MusicStore.Infrastructure.Repositories;

namespace MusicStore.Nosql.Repositories;

public class LiteDbRepository<T> : IRepository<T>, IDisposable where T : class
{
    private readonly LiteDatabase _database;
    private readonly ILiteCollection<T> _collection;
    private readonly string _collectionName;

    public string DatabasePath { get; }

    public LiteDbRepository(string databasePath, string? collectionName = null)
    {
        if (string.IsNullOrWhiteSpace(databasePath))
        {
            throw new ArgumentException("Шлях до NoSQL БД не може бути порожнім.", nameof(databasePath));
        }

        string? dir = Path.GetDirectoryName(Path.GetFullPath(databasePath));
        if (!string.IsNullOrWhiteSpace(dir))
        {
            Directory.CreateDirectory(dir);
        }

        DatabasePath = databasePath;
        _collectionName = collectionName ?? $"{typeof(T).Name}s";
        _database = new LiteDatabase($"Filename={databasePath};Connection=shared");
        _collection = _database.GetCollection<T>(_collectionName);
    }

    public Task<T> GetByIdAsync(int id)
    {
        T? item = _collection.FindById(new BsonValue(id));
        return Task.FromResult(item!);
    }

    public Task<IEnumerable<T>> GetAllAsync()
    {
        IEnumerable<T> items = _collection.FindAll().ToList();
        return Task.FromResult(items);
    }

    public Task AddAsync(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _collection.Insert(entity);
        return Task.CompletedTask;
    }

    public Task Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _collection.Update(entity);
        return Task.CompletedTask;
    }

    public Task Delete(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        BsonDocument doc = _database.Mapper.ToDocument(entity);
        if (doc.TryGetValue("_id", out BsonValue? idValue) && idValue is not null)
        {
            _collection.Delete(idValue);
        }

        return Task.CompletedTask;
    }

    public void ClearCollection()
    {
        _collection.DeleteAll();
    }

    public IReadOnlyList<string> ExportRawDocumentsAsJson()
    {
        ILiteCollection<BsonDocument> raw = _database.GetCollection(_collectionName);
        return raw.FindAll()
            .Select(doc => JsonSerializer.Serialize(doc, indent: true))
            .ToList();
    }

    public void Dispose()
    {
        _database.Dispose();
    }
}
