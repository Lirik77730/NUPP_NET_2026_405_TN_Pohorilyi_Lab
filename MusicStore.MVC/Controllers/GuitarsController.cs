using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStore.Infrastructure.Data;
using MusicStore.Infrastructure.Models;

namespace MusicStore.MVC.Controllers;

public class GuitarsController : Controller
{
    private readonly MusicStoreContext _context;

    public GuitarsController(MusicStoreContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        List<GuitarModel> guitars = await _context.Guitars.OrderBy(g => g.Id).ToListAsync();
        return View(guitars);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        GuitarModel? guitar = await _context.Guitars.FirstOrDefaultAsync(g => g.Id == id);
        return guitar is null ? NotFound() : View(guitar);
    }

    public IActionResult Create()
    {
        return View(new GuitarModel { StringsCount = 6, ManufactureYear = DateTime.Now.Year, IsElectric = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GuitarModel guitar)
    {
        if (!ModelState.IsValid) return View(guitar);

        guitar.ExternalId = Guid.NewGuid();
        _context.Guitars.Add(guitar);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        GuitarModel? guitar = await _context.Guitars.FindAsync(id);
        return guitar is null ? NotFound() : View(guitar);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GuitarModel guitar)
    {
        if (id != guitar.Id) return NotFound();
        if (!ModelState.IsValid) return View(guitar);

        GuitarModel? existing = await _context.Guitars.FindAsync(id);
        if (existing is null) return NotFound();

        existing.Name = guitar.Name;
        existing.Brand = guitar.Brand;
        existing.Price = guitar.Price;
        existing.ManufactureYear = guitar.ManufactureYear;
        existing.StringsCount = guitar.StringsCount;
        existing.BodyMaterial = guitar.BodyMaterial;
        existing.IsElectric = guitar.IsElectric;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        GuitarModel? guitar = await _context.Guitars.FirstOrDefaultAsync(g => g.Id == id);
        return guitar is null ? NotFound() : View(guitar);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        GuitarModel? guitar = await _context.Guitars.FindAsync(id);
        if (guitar is not null)
        {
            _context.Guitars.Remove(guitar);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
