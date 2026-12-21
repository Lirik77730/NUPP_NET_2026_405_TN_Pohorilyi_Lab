using System.Collections;
using System.Collections.Concurrent;
using System.Text.Encodings.Web;
using System.Text.Json;
using MusicStore.Common.Interfaces;

namespace MusicStore.Common.Services;

public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : class, IEntity
{
    private readonly ConcurrentDictionary<Guid, T> _storage = new();
    private readonly SemaphoreSlim _fileLock = new(1, 1);

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public string FilePath { get; }

    public CrudServiceAsync(string filePath = "data.json")
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Шлях до файлу не може бути порожнім.", nameof(filePath));
        }

        FilePath = filePath;
    }

    public Task<bool> CreateAsync(T element)
    {
        if (element is null)
        {
            return Task.FromResult(false);
        }

        if (element.Id == Guid.Empty)
        {
            element.Id = Guid.NewGuid();
        }

        return Task.FromResult(_storage.TryAdd(element.Id, element));
    }

    public Task<T> ReadAsync(Guid id)
    {
        return Task.FromResult(_storage.TryGetValue(id, out T? element) ? element : default!);
    }

    public Task<IEnumerable<T>> ReadAllAsync()
    {
        IEnumerable<T> snapshot = _storage.Values.ToList();
        return Task.FromResult(snapshot);
    }

    public Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        if (page < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "Номер сторінки має бути >= 1.");
        }

        if (amount < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Кількість елементів на сторінці має бути >= 1.");
        }

        IEnumerable<T> pageItems = _storage.Values
            .OrderBy(item => item.Id)
            .Skip((page - 1) * amount)
            .Take(amount)
            .ToList();

        return Task.FromResult(pageItems);
    }

    public Task<bool> UpdateAsync(T element)
    {
        if (element is null)
        {
            return Task.FromResult(false);
        }

        while (true)
        {
            if (!_storage.TryGetValue(element.Id, out T? existing))
            {
                return Task.FromResult(false);
            }

            if (_storage.TryUpdate(element.Id, element, existing))
            {
                return Task.FromResult(true);
            }
        }
    }

    public Task<bool> RemoveAsync(T element)
    {
        if (element is null)
        {
            return Task.FromResult(false);
        }

        return Task.FromResult(_storage.TryRemove(element.Id, out _));
    }

    public async Task<bool> SaveAsync()
    {
        await _fileLock.WaitAsync().ConfigureAwait(false);
        try
        {
            string? directory = Path.GetDirectoryName(Path.GetFullPath(FilePath));
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            List<T> snapshot = _storage.Values.ToList();
            await using FileStream stream = new(
                FilePath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 4096,
                useAsync: true);

            await JsonSerializer.SerializeAsync(stream, snapshot, JsonOptions).ConfigureAwait(false);
            await stream.FlushAsync().ConfigureAwait(false);
            return true;
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public async Task<bool> LoadAsync()
    {
        await _fileLock.WaitAsync().ConfigureAwait(false);
        try
        {
            if (!File.Exists(FilePath))
            {
                return false;
            }

            await using FileStream stream = new(
                FilePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 4096,
                useAsync: true);

            List<T> items = await JsonSerializer.DeserializeAsync<List<T>>(stream, JsonOptions).ConfigureAwait(false)
                ?? new List<T>();

            _storage.Clear();
            foreach (T item in items)
            {
                _storage[item.Id] = item;
            }

            return true;
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        return _storage.Values.ToList().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
