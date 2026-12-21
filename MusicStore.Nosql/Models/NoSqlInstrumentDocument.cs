namespace MusicStore.Nosql.Models;

public class NoSqlInstrumentDocument
{
    public int Id { get; set; }
    public Guid ExternalId { get; set; } = Guid.NewGuid();
    public string InstrumentType { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int ManufactureYear { get; set; }
    public List<string> Tags { get; set; } = new();
    public Dictionary<string, string> Specs { get; set; } = new();

    public override string ToString()
    {
        string tags = string.Join(", ", Tags);
        return $"[NoSQL #{Id}] ({InstrumentType}) {Brand} {Name} ({ManufactureYear}) | {Price:N2} UAH | Теги: [{tags}]";
    }
}
