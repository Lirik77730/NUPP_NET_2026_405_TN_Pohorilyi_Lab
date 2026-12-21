using MusicStore.Common.Interfaces;

namespace MusicStore.Common.Models;

public class Order : IEntity
{
    // статичне поле
    private static int _orderSequence;

    // статичне поле
    public static readonly decimal TaxRate;

    // делегат
    public delegate void OrderStatusChangedHandler(Order order, string oldStatus, string newStatus);

    // подія
    public event OrderStatusChangedHandler? StatusChanged;

    public Guid Id { get; set; } = Guid.NewGuid();
    public string OrderNumber { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Нове";
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // статичний конструктор
    static Order()
    {
        _orderSequence = 1000;
        TaxRate = 0.20m;
    }

    // конструктор
    public Order()
    {
    }

    // конструктор
    public Order(Guid customerId, decimal totalAmount)
    {
        OrderNumber = GenerateOrderNumber();
        CustomerId = customerId;
        TotalAmount = totalAmount;
        Status = "Нове";
        CreatedAt = DateTime.Now;
    }

    // метод
    public void ChangeStatus(string newStatus)
    {
        if (string.IsNullOrWhiteSpace(newStatus))
        {
            throw new ArgumentException("Новий статус не може бути порожнім.", nameof(newStatus));
        }

        string oldStatus = Status;
        Status = newStatus;
        StatusChanged?.Invoke(this, oldStatus, newStatus);
    }

    // метод
    public string GetSummary()
    {
        return $"Замовлення {OrderNumber} | Клієнт ID: {CustomerId} | Сума: {Instrument.FormatPrice(TotalAmount)} | Статус: {Status} | Дата: {CreatedAt:yyyy-MM-dd HH:mm}";
    }

    // статичний метод
    public static string GenerateOrderNumber()
    {
        _orderSequence++;
        return $"ORD-{DateTime.Now:yyyy}-{_orderSequence}";
    }

    // метод
    public override string ToString()
    {
        return GetSummary();
    }
}
