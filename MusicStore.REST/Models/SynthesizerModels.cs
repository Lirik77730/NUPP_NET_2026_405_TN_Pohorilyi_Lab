using System.ComponentModel.DataAnnotations;

namespace MusicStore.REST.Models;

public class SynthesizerDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int ManufactureYear { get; set; }
    public int KeysCount { get; set; }
    public int Polyphony { get; set; }
    public bool HasMidi { get; set; }
}

public class CreateSynthesizerRequest
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Brand { get; set; } = string.Empty;

    [Range(0.01, 10_000_000)]
    public decimal Price { get; set; }

    [Range(1950, 2100)]
    public int ManufactureYear { get; set; }

    [Range(12, 88)]
    public int KeysCount { get; set; } = 61;

    [Range(1, 256)]
    public int Polyphony { get; set; } = 8;

    public bool HasMidi { get; set; } = true;
}

public class UpdateSynthesizerRequest
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Brand { get; set; } = string.Empty;

    [Range(0.01, 10_000_000)]
    public decimal Price { get; set; }

    [Range(1950, 2100)]
    public int ManufactureYear { get; set; }

    [Range(12, 88)]
    public int KeysCount { get; set; }

    [Range(1, 256)]
    public int Polyphony { get; set; }

    public bool HasMidi { get; set; }
}
