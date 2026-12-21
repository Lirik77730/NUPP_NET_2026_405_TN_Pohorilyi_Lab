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

    // статичний метод (фабрика генерації випадкових об'єктів для Лаб №2)
    public static Customer CreateNew()
    {
        string[] firstNames = ["Іван", "Олена", "Максим", "Анна", "Дмитро", "Софія", "Артем", "Марія"];
        string[] lastNames = ["Петренко", "Коваленко", "Шевченко", "Бондар", "Ткаченко", "Мельник", "Сидоренко", "Погорілий"];
        string[] domains = ["nupp.edu.ua", "gmail.com", "ukr.net", "outlook.com"];

        Random rng = Random.Shared;
        string first = firstNames[rng.Next(firstNames.Length)];
        string last = lastNames[rng.Next(lastNames.Length)];
        int suffix = rng.Next(100, 9999);
        string email = $"user{suffix}@{domains[rng.Next(domains.Length)]}";
        string phone = $"+380{rng.Next(50, 99)}{rng.Next(1000000, 9999999)}";
        double discount = rng.Next(0, 5) * 5.0;

        return new Customer($"{first} {last}", email, phone, discount);
    }
}
