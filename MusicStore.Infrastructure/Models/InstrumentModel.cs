namespace MusicStore.Infrastructure.Models;

public abstract class InstrumentModel : IIdentifiableModel
{
    public int Id { get; set; }
    public Guid ExternalId { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int ManufactureYear { get; set; }

    // Зв'язок багато-до-багатьох (M:N) із замовленнями
    public ICollection<OrderModel> Orders { get; set; } = new List<OrderModel>();
}
