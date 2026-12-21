using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStore.Infrastructure.Data;
using MusicStore.MVC.Models;

namespace MusicStore.MVC.Controllers;

public class HomeController : Controller
{
    private readonly MusicStoreContext _context;

    public HomeController(MusicStoreContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.GuitarsCount = await _context.Guitars.CountAsync();
        ViewBag.SynthesizersCount = await _context.Synthesizers.CountAsync();
        ViewBag.CustomersCount = await _context.Customers.CountAsync();
        ViewBag.OrdersCount = await _context.Orders.CountAsync();
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
