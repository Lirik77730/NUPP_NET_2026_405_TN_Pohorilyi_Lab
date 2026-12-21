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
}
