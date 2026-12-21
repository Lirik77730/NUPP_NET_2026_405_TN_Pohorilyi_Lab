namespace MusicStore.Infrastructure.Models;

public class OrderModel : IIdentifiableModel
{
    public int Id { get; set; }
    public Guid ExternalId { get; set; } = Guid.NewGuid();
    public string OrderNumber { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Нове";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Навігаційна властивість для зв'язку 1:N (багато замовлень -> один клієнт)
    public CustomerModel Customer { get; set; } = null!;

    // Навігаційна властивість для зв'язку M:N (замовлення <-> інструменти)
    public ICollection<InstrumentModel> Instruments { get; set; } = new List<InstrumentModel>();
}
