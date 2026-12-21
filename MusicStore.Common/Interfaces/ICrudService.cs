namespace MusicStore.Common.Interfaces;

public interface ICrudService<T>
{
    public void Create(T element);
    public T Read(Guid id);
    public IEnumerable<T> ReadAll();
    public void Update(T element);
    public void Remove(T element);

    // Додаткове завдання: збереження та завантаження у серіалізованому вигляді
    public void Save(string FilePath);
    public void Load(string FilePath);
}
