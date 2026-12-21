namespace MusicStore.Common.Models;

public class Guitar : Instrument
{
    public int StringsCount { get; set; }
    public string BodyMaterial { get; set; } = string.Empty;
    public bool IsElectric { get; set; }

    // конструктор
    public Guitar() : base()
    {
    }

    // конструктор
    public Guitar(
        string name,
        string brand,
        decimal price,
        int manufactureYear,
        int stringsCount,
        string bodyMaterial,
        bool isElectric)
        : base(name, brand, price, manufactureYear)
    {
        StringsCount = stringsCount;
        BodyMaterial = bodyMaterial;
        IsElectric = isElectric;
    }

    // метод
    public override string PlaySample()
    {
        string type = IsElectric ? "електрогітари" : "акустичної гітари";
        return $"Звучить риф {type} {Brand} {Name} ({StringsCount} струн, корпус: {BodyMaterial}).";
    }

    // метод
    public override string GetDescription()
    {
        string kind = IsElectric ? "Електрогітара" : "Акустична гітара";
        return $"[{kind}] {base.GetDescription()} | Струн: {StringsCount}, Матеріал: {BodyMaterial}";
    }

    // статичний метод (фабрика генерації випадкових об'єктів для Лаб №2)
    public static Guitar CreateNew()
    {
        string[] brands = ["Fender", "Gibson", "Ibanez", "Yamaha", "PRS", "ESP", "Taylor", "Martin"];
        string[] models = ["Stratocaster", "Les Paul", "RG550", "Pacifica", "Custom 24", "EC-1000", "214ce", "D-28"];
        string[] materials = ["Вільха", "Махагоні", "Ясен", "Клен", "Липа", "Палісандр"];
        int[] stringOptions = [6, 6, 6, 7, 12];

        Random rng = Random.Shared;
        string brand = brands[rng.Next(brands.Length)];
        string model = $"{models[rng.Next(models.Length)]} #{rng.Next(100, 999)}";
        decimal price = Math.Round((decimal)(rng.NextDouble() * 108_000 + 12_000), 2);
        int year = rng.Next(1975, 2026);
        int stringsCount = stringOptions[rng.Next(stringOptions.Length)];
        string material = materials[rng.Next(materials.Length)];
        bool isElectric = rng.Next(0, 10) < 7;

        return new Guitar(model, brand, price, year, stringsCount, material, isElectric);
    }
}
