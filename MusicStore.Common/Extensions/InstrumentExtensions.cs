using MusicStore.Common.Models;

namespace MusicStore.Common.Extensions;

public static class InstrumentExtensions
{
    // метод розширення
    public static string ToCatalogLabel(this Instrument instrument)
    {
        return $"[{instrument.Brand}] {instrument.Name} ({instrument.ManufactureYear}) — {Instrument.FormatPrice(instrument.Price)}";
    }

    // метод розширення
    public static bool IsVintage(this Instrument instrument, int yearsThreshold = 20)
    {
        return (DateTime.Now.Year - instrument.ManufactureYear) >= yearsThreshold;
    }

    // метод розширення
    public static decimal CalculatePriceWithTax(this Instrument instrument)
    {
        return Math.Round(instrument.Price * (1 + Order.TaxRate), 2);
    }
}
