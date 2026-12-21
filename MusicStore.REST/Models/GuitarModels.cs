using System.ComponentModel.DataAnnotations;

namespace MusicStore.REST.Models;

public class GuitarDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int ManufactureYear { get; set; }
    public int StringsCount { get; set; }
    public string BodyMaterial { get; set; } = string.Empty;
    public bool IsElectric { get; set; }
}

public class CreateGuitarRequest
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Brand { get; set; } = string.Empty;

    [Range(0.01, 10_000_000)]
    public decimal Price { get; set; }

    [Range(1900, 2100)]
    public int ManufactureYear { get; set; }

    [Range(4, 18)]
    public int StringsCount { get; set; } = 6;

    [Required]
    [StringLength(80)]
    public string BodyMaterial { get; set; } = string.Empty;

    public bool IsElectric { get; set; } = true;
}

public class UpdateGuitarRequest
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Brand { get; set; } = string.Empty;

    [Range(0.01, 10_000_000)]
    public decimal Price { get; set; }

    [Range(1900, 2100)]
    public int ManufactureYear { get; set; }

    [Range(4, 18)]
    public int StringsCount { get; set; }

    [Required]
    [StringLength(80)]
    public string BodyMaterial { get; set; } = string.Empty;

    public bool IsElectric { get; set; }
}
