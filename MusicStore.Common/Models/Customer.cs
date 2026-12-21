using MusicStore.Common.Interfaces;

namespace MusicStore.Common.Models;

public class Customer : IEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public double DiscountPercent { get; set; }

    // конструктор
    public Customer()
    {
    }

    // конструктор
    public Customer(string fullName, string email, string phone, double discountPercent = 0)
    {
        FullName = fullName;
        Email = email;
        Phone = phone;
        DiscountPercent = discountPercent;
    }

    // метод
    public string GetContactCard()
    {
        return $"Клієнт: {FullName} | Email: {Email} | Тел.: {Phone} | Знижка: {DiscountPercent:0.##}% | ID: {Id}";
    }

    // статичний метод
    public static bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        int atIndex = email.IndexOf('@');
        if (atIndex <= 0 || atIndex != email.LastIndexOf('@'))
        {
            return false;
        }

        int dotIndex = email.IndexOf('.', atIndex + 1);
        return dotIndex > atIndex + 1 && dotIndex < email.Length - 1;
    }

    // метод
    public override string ToString()
    {
        return GetContactCard();
    }
}
