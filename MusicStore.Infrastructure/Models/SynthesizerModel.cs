namespace MusicStore.Infrastructure.Models;

public class SynthesizerModel : InstrumentModel
{
    public int KeysCount { get; set; }
    public int Polyphony { get; set; }
    public bool HasMidi { get; set; }
}
