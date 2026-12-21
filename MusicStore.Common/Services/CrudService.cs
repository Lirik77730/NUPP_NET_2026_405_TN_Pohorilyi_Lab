using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using MusicStore.Common.Interfaces;

namespace MusicStore.Common.Services;

public class CrudService<T> : ICrudService<T> where T : class, IEntity
{
    private readonly Dictionary<Guid, T> _storage = new();

    // статичне поле
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    // метод
    public void Create(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (element.Id == Guid.Empty)
        {
            element.Id = Guid.NewGuid();
        }

        if (_storage.ContainsKey(element.Id))
        {
            throw new InvalidOperationException($"Елемент із ID '{element.Id}' уже існує в колекції.");
        }

        _storage.Add(element.Id, element);
    }

    // метод
    public T Read(Guid id)
    {
        return _storage.TryGetValue(id, out T? element) ? element : default!;
    }

    // метод
    public IEnumerable<T> ReadAll()
    {
        return _storage.Values.ToList();
    }

    // метод
    public void Update(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (!_storage.ContainsKey(element.Id))
        {
            throw new KeyNotFoundException($"Елемент із ID '{element.Id}' не знайдено для оновлення.");
        }

        _storage[element.Id] = element;
    }

    // метод
    public void Remove(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        _storage.Remove(element.Id);
    }

    // метод (додаткове завдання: серіалізація у JSON-файл)
    public void Save(string FilePath)
    {
        if (string.IsNullOrWhiteSpace(FilePath))
        {
            throw new ArgumentException("Шлях до файлу не може бути порожнім.", nameof(FilePath));
        }

        string? directory = Path.GetDirectoryName(Path.GetFullPath(FilePath));
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        List<T> items = _storage.Values.ToList();
        string json = JsonSerializer.Serialize(items, JsonOptions);
        File.WriteAllText(FilePath, json, Encoding.UTF8);
    }

    // метод (додаткове завдання: десеріалізація із JSON-файлу)
    public void Load(string FilePath)
    {
        if (string.IsNullOrWhiteSpace(FilePath))
        {
            throw new ArgumentException("Шлях до файлу не може бути порожнім.", nameof(FilePath));
        }

        if (!File.Exists(FilePath))
        {
            throw new FileNotFoundException("Файл із серіалізованими даними не знайдено.", FilePath);
        }

        string json = File.ReadAllText(FilePath, Encoding.UTF8);
        List<T> items = JsonSerializer.Deserialize<List<T>>(json, JsonOptions) ?? new List<T>();

        _storage.Clear();
        foreach (T item in items)
        {
            _storage[item.Id] = item;
        }
    }
}
