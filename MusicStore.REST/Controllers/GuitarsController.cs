using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicStore.Common.Interfaces;
using MusicStore.Common.Models;
using MusicStore.REST.Models;

namespace MusicStore.REST.Controllers;

[ApiController]
[Route("api/guitars")]
public class GuitarsController : ControllerBase
{
    private readonly ICrudServiceAsync<Guitar> _guitarService;

    public GuitarsController(ICrudServiceAsync<Guitar> guitarService)
    {
        _guitarService = guitarService;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<GuitarDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<GuitarDto>>> GetAll([FromQuery] int? page, [FromQuery] int? amount)
    {
        IEnumerable<Guitar> items;
        if (page.HasValue || amount.HasValue)
        {
            int p = page ?? 1;
            int a = amount ?? 10;
            if (p < 1 || a < 1)
            {
                return BadRequest(new { message = "Параметри page та amount мають бути >= 1." });
            }

            items = await _guitarService.ReadAllAsync(p, a);
        }
        else
        {
            items = await _guitarService.ReadAllAsync();
        }

        return Ok(items.Select(ToDto));
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(GuitarDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GuitarDto>> GetById(Guid id)
    {
        Guitar? guitar = await _guitarService.ReadAsync(id);
        if (guitar is null)
        {
            return NotFound(new { message = $"Гітару з ID '{id}' не знайдено." });
        }

        return Ok(ToDto(guitar));
    }

    [HttpPost]
    [Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Admin}")]
    [ProducesResponseType(typeof(GuitarDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<GuitarDto>> Create([FromBody] CreateGuitarRequest request)
    {
        var guitar = new Guitar(
            request.Name,
            request.Brand,
            request.Price,
            request.ManufactureYear,
            request.StringsCount,
            request.BodyMaterial,
            request.IsElectric);

        bool created = await _guitarService.CreateAsync(guitar);
        if (!created)
        {
            return BadRequest(new { message = "Не вдалося створити запис гітари." });
        }

        await _guitarService.SaveAsync();
        GuitarDto dto = ToDto(guitar);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Admin}")]
    [ProducesResponseType(typeof(GuitarDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<GuitarDto>> Update(Guid id, [FromBody] UpdateGuitarRequest request)
    {
        Guitar? existing = await _guitarService.ReadAsync(id);
        if (existing is null)
        {
            return NotFound(new { message = $"Гітару з ID '{id}' не знайдено." });
        }

        existing.Name = request.Name;
        existing.Brand = request.Brand;
        existing.Price = request.Price;
        existing.ManufactureYear = request.ManufactureYear;
        existing.StringsCount = request.StringsCount;
        existing.BodyMaterial = request.BodyMaterial;
        existing.IsElectric = request.IsElectric;

        await _guitarService.UpdateAsync(existing);
        await _guitarService.SaveAsync();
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
        Guitar? existing = await _guitarService.ReadAsync(id);
        if (existing is null)
        {
            return NotFound(new { message = $"Гітару з ID '{id}' не знайдено." });
        }

        await _guitarService.RemoveAsync(existing);
        await _guitarService.SaveAsync();
        return NoContent();
    }

    private static GuitarDto ToDto(Guitar g) => new()
    {
        Id = g.Id,
        Name = g.Name,
        Brand = g.Brand,
        Price = g.Price,
        ManufactureYear = g.ManufactureYear,
        StringsCount = g.StringsCount,
        BodyMaterial = g.BodyMaterial,
        IsElectric = g.IsElectric
    };
}
