namespace MusicStore.Infrastructure.Models;

public class CustomerModel : IIdentifiableModel
{
    public int Id { get; set; }
    public Guid ExternalId { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public double DiscountPercent { get; set; }

    // Зв'язок один-до-одного (1:1) із профілем клієнта
    public CustomerProfileModel? Profile { get; set; }

    // Зв'язок один-до-багатьох (1:N) із замовленнями
    public ICollection<OrderModel> Orders { get; set; } = new List<OrderModel>();
}
