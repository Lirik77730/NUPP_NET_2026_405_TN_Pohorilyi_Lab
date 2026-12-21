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
}
