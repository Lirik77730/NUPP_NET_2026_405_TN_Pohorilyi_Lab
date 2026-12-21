using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicStore.Common.Interfaces;
using MusicStore.Common.Models;
using MusicStore.REST.Models;

namespace MusicStore.REST.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly ICrudServiceAsync<Customer> _customerService;

    public CustomersController(ICrudServiceAsync<Customer> customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    [Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Admin}")]
    [ProducesResponseType(typeof(IEnumerable<CustomerDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<CustomerDto>>> GetAll([FromQuery] int? page, [FromQuery] int? amount)
    {
        IEnumerable<Customer> items;
        if (page.HasValue || amount.HasValue)
        {
            int p = page ?? 1;
            int a = amount ?? 10;
            if (p < 1 || a < 1)
            {
                return BadRequest(new { message = "Параметри page та amount мають бути >= 1." });
            }

            items = await _customerService.ReadAllAsync(p, a);
        }
        else
        {
            items = await _customerService.ReadAllAsync();
        }

        return Ok(items.Select(ToDto));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Admin}")]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerDto>> GetById(Guid id)
    {
        Customer? customer = await _customerService.ReadAsync(id);
        if (customer is null)
        {
            return NotFound(new { message = $"Клієнта з ID '{id}' не знайдено." });
        }

        return Ok(ToDto(customer));
    }

    [HttpPost]
    [Authorize(Roles = $"{AppRoles.Customer},{AppRoles.Manager},{AppRoles.Admin}")]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CustomerDto>> Create([FromBody] CreateCustomerRequest request)
    {
        var customer = new Customer(
            request.FullName,
            request.Email,
            request.Phone,
            request.DiscountPercent);

        bool created = await _customerService.CreateAsync(customer);
        if (!created)
        {
            return BadRequest(new { message = "Не вдалося створити запис клієнта." });
        }

        await _customerService.SaveAsync();
        CustomerDto dto = ToDto(customer);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Admin}")]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CustomerDto>> Update(Guid id, [FromBody] UpdateCustomerRequest request)
    {
        Customer? existing = await _customerService.ReadAsync(id);
        if (existing is null)
        {
            return NotFound(new { message = $"Клієнта з ID '{id}' не знайдено." });
        }

        existing.FullName = request.FullName;
        existing.Email = request.Email;
        existing.Phone = request.Phone;
        existing.DiscountPercent = request.DiscountPercent;

        await _customerService.UpdateAsync(existing);
        await _customerService.SaveAsync();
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
        Customer? existing = await _customerService.ReadAsync(id);
        if (existing is null)
        {
            return NotFound(new { message = $"Клієнта з ID '{id}' не знайдено." });
        }

        await _customerService.RemoveAsync(existing);
        await _customerService.SaveAsync();
        return NoContent();
    }

    private static CustomerDto ToDto(Customer c) => new()
    {
        Id = c.Id,
        FullName = c.FullName,
        Email = c.Email,
        Phone = c.Phone,
        DiscountPercent = c.DiscountPercent
    };
}
