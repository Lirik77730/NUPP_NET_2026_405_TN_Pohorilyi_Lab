namespace MusicStore.Infrastructure.Models;

public class CustomerProfileModel
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string ShippingAddress { get; set; } = string.Empty;
    public string LoyaltyCardNumber { get; set; } = string.Empty;
    public string PreferredGenre { get; set; } = string.Empty;

    // Навігаційна властивість для зв'язку 1:1
    public CustomerModel Customer { get; set; } = null!;
}
