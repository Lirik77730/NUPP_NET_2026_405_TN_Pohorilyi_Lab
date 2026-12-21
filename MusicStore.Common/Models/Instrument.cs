using System.Text.Json.Serialization;
using MusicStore.Common.Interfaces;

namespace MusicStore.Common.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(Guitar), "guitar")]
[JsonDerivedType(typeof(Synthesizer), "synthesizer")]
public abstract class Instrument : IEntity
{
    // статичне поле
    public static int TotalCreatedCount;

    // статичне поле
    public static readonly string StoreCurrency;

    // делегат
    public delegate void PriceChangedHandler(Instrument instrument, decimal oldPrice, decimal newPrice);

    // подія
    public event PriceChangedHandler? PriceChanged;

    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int ManufactureYear { get; set; }

    // статичний конструктор
    static Instrument()
    {
        TotalCreatedCount = 0;
        StoreCurrency = "UAH";
    }

    // конструктор
    protected Instrument()
    {
        Interlocked.Increment(ref TotalCreatedCount);
    }

    // конструктор
    protected Instrument(string name, string brand, decimal price, int manufactureYear)
        : this()
    {
        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Ціна не може бути від'ємною.");
        }

        Name = name;
        Brand = brand;
        Price = price;
        ManufactureYear = manufactureYear;
    }

    // метод
    public void ApplyDiscount(decimal percent)
    {
        if (percent <= 0 || percent >= 100)
        {
            throw new ArgumentOutOfRangeException(nameof(percent), "Відсоток знижки має бути в межах (0; 100).");
        }

        decimal oldPrice = Price;
        Price = Math.Round(Price * (1 - percent / 100m), 2);
        PriceChanged?.Invoke(this, oldPrice, Price);
    }

    // метод
    public virtual string GetDescription()
    {
        return $"{Brand} {Name} ({ManufactureYear} р.) | Ціна: {FormatPrice(Price)} | ID: {Id}";
    }

    // метод
    public abstract string PlaySample();

    // статичний метод
    public static string FormatPrice(decimal amount)
    {
        return $"{amount:N2} {StoreCurrency}";
    }

    // статичний метод
    public static int GetTotalCreatedCount()
    {
        return TotalCreatedCount;
    }

    // метод
    public override string ToString()
    {
        return GetDescription();
    }
}
