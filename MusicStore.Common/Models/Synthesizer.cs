namespace MusicStore.Common.Models;

public class Synthesizer : Instrument
{
    public int KeysCount { get; set; }
    public int Polyphony { get; set; }
    public bool HasMidi { get; set; }

    // конструктор
    public Synthesizer() : base()
    {
    }

    // конструктор
    public Synthesizer(
        string name,
        string brand,
        decimal price,
        int manufactureYear,
        int keysCount,
        int polyphony,
        bool hasMidi)
        : base(name, brand, price, manufactureYear)
    {
        KeysCount = keysCount;
        Polyphony = polyphony;
        HasMidi = hasMidi;
    }

    // метод
    public override string PlaySample()
    {
        string midiInfo = HasMidi ? "з MIDI-синхронізацією" : "в автономному режимі";
        return $"Звучить аналоговий пад синтезатора {Brand} {Name} ({KeysCount} клавіш, {Polyphony}-голосна поліфонія, {midiInfo}).";
    }

    // метод
    public override string GetDescription()
    {
        string midiLabel = HasMidi ? "Так" : "Ні";
        return $"[Синтезатор] {base.GetDescription()} | Клавіш: {KeysCount}, Поліфонія: {Polyphony}, MIDI: {midiLabel}";
    }

    // статичний метод (фабрика генерації випадкових об'єктів для Лаб №2)
    public static Synthesizer CreateNew()
    {
        string[] brands = ["Roland", "Korg", "Moog", "Yamaha", "Sequential", "Nord", "Arturia"];
        string[] models = ["Juno-106", "Minilogue XD", "Subsequent 37", "MODX+", "Prophet-6", "Lead A1", "PolyBrute"];
        int[] keyOptions = [25, 37, 49, 61, 76, 88];
        int[] polyphonyOptions = [4, 6, 8, 12, 16, 32, 64];

        Random rng = Random.Shared;
        string brand = brands[rng.Next(brands.Length)];
        string model = $"{models[rng.Next(models.Length)]} Mk{rng.Next(1, 5)}";
        decimal price = Math.Round((decimal)(rng.NextDouble() * 135_000 + 15_000), 2);
        int year = rng.Next(1980, 2026);
        int keysCount = keyOptions[rng.Next(keyOptions.Length)];
        int polyphony = polyphonyOptions[rng.Next(polyphonyOptions.Length)];
        bool hasMidi = rng.Next(0, 10) < 9;

        return new Synthesizer(model, brand, price, year, keysCount, polyphony, hasMidi);
    }
}
