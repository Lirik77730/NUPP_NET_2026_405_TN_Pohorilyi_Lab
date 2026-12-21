using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicStore.Common.Interfaces;
using MusicStore.Common.Models;
using MusicStore.REST.Models;

namespace MusicStore.REST.Controllers;

[ApiController]
[Route("api/synthesizers")]
public class SynthesizersController : ControllerBase
{
    private readonly ICrudServiceAsync<Synthesizer> _synthesizerService;

    public SynthesizersController(ICrudServiceAsync<Synthesizer> synthesizerService)
    {
        _synthesizerService = synthesizerService;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<SynthesizerDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<SynthesizerDto>>> GetAll([FromQuery] int? page, [FromQuery] int? amount)
    {
        IEnumerable<Synthesizer> items;
        if (page.HasValue || amount.HasValue)
        {
            int p = page ?? 1;
            int a = amount ?? 10;
            if (p < 1 || a < 1)
            {
                return BadRequest(new { message = "Параметри page та amount мають бути >= 1." });
            }

            items = await _synthesizerService.ReadAllAsync(p, a);
        }
        else
        {
            items = await _synthesizerService.ReadAllAsync();
        }

        return Ok(items.Select(ToDto));
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(SynthesizerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SynthesizerDto>> GetById(Guid id)
    {
        Synthesizer? synth = await _synthesizerService.ReadAsync(id);
        if (synth is null)
        {
            return NotFound(new { message = $"Синтезатор з ID '{id}' не знайдено." });
        }

        return Ok(ToDto(synth));
    }

    [HttpPost]
    [Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Admin}")]
    [ProducesResponseType(typeof(SynthesizerDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SynthesizerDto>> Create([FromBody] CreateSynthesizerRequest request)
    {
        var synth = new Synthesizer(
            request.Name,
            request.Brand,
            request.Price,
            request.ManufactureYear,
            request.KeysCount,
            request.Polyphony,
            request.HasMidi);

        bool created = await _synthesizerService.CreateAsync(synth);
        if (!created)
        {
            return BadRequest(new { message = "Не вдалося створити запис синтезатора." });
        }

        await _synthesizerService.SaveAsync();
        SynthesizerDto dto = ToDto(synth);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Admin}")]
    [ProducesResponseType(typeof(SynthesizerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SynthesizerDto>> Update(Guid id, [FromBody] UpdateSynthesizerRequest request)
    {
        Synthesizer? existing = await _synthesizerService.ReadAsync(id);
        if (existing is null)
        {
            return NotFound(new { message = $"Синтезатор з ID '{id}' не знайдено." });
        }

        existing.Name = request.Name;
        existing.Brand = request.Brand;
        existing.Price = request.Price;
        existing.ManufactureYear = request.ManufactureYear;
        existing.KeysCount = request.KeysCount;
        existing.Polyphony = request.Polyphony;
        existing.HasMidi = request.HasMidi;

        await _synthesizerService.UpdateAsync(existing);
        await _synthesizerService.SaveAsync();
        return Ok(ToDto(existing));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        Synthesizer? existing = await _synthesizerService.ReadAsync(id);
        if (existing is null)
        {
            return NotFound(new { message = $"Синтезатор з ID '{id}' не знайдено." });
        }

        await _synthesizerService.RemoveAsync(existing);
        await _synthesizerService.SaveAsync();
        return NoContent();
    }

    private static SynthesizerDto ToDto(Synthesizer s) => new()
    {
        Id = s.Id,
        Name = s.Name,
        Brand = s.Brand,
        Price = s.Price,
        ManufactureYear = s.ManufactureYear,
        KeysCount = s.KeysCount,
        Polyphony = s.Polyphony,
        HasMidi = s.HasMidi
    };
}
