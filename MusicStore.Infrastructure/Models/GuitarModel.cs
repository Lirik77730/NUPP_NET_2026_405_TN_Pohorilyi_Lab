namespace MusicStore.Infrastructure.Models;

public class GuitarModel : InstrumentModel
{
    public int StringsCount { get; set; }
    public string BodyMaterial { get; set; } = string.Empty;
    public bool IsElectric { get; set; }
}
