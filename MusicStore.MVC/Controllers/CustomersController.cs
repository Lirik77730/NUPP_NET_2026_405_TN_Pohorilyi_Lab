using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStore.Infrastructure.Data;
using MusicStore.Infrastructure.Models;

namespace MusicStore.MVC.Controllers;

public class CustomersController : Controller
{
    private readonly MusicStoreContext _context;

    public CustomersController(MusicStoreContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        List<CustomerModel> customers = await _context.Customers
            .Include(c => c.Profile)
            .Include(c => c.Orders)
            .OrderBy(c => c.Id)
            .ToListAsync();
        return View(customers);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        CustomerModel? customer = await _context.Customers
            .Include(c => c.Profile)
            .Include(c => c.Orders)
                .ThenInclude(o => o.Instruments)
            .FirstOrDefaultAsync(c => c.Id == id);
        return customer is null ? NotFound() : View(customer);
    }

    public IActionResult Create()
    {
        return View(new CustomerModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CustomerModel customer)
    {
        if (!ModelState.IsValid) return View(customer);

        customer.ExternalId = Guid.NewGuid();
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        CustomerModel? customer = await _context.Customers.FindAsync(id);
        return customer is null ? NotFound() : View(customer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CustomerModel customer)
    {
        if (id != customer.Id) return NotFound();
        if (!ModelState.IsValid) return View(customer);

        CustomerModel? existing = await _context.Customers.FindAsync(id);
        if (existing is null) return NotFound();

        existing.FullName = customer.FullName;
        existing.Email = customer.Email;
        existing.Phone = customer.Phone;
        existing.DiscountPercent = customer.DiscountPercent;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        CustomerModel? customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == id);
        return customer is null ? NotFound() : View(customer);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        CustomerModel? customer = await _context.Customers.FindAsync(id);
        if (customer is not null)
        {
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
