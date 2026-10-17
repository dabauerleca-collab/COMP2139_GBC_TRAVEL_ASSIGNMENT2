/*using System.Diagnostics;
using COMP2139_GBC_TRAVEL.Data;
using Microsoft.AspNetCore.Mvc;
using COMP2139_GBC_TRAVEL.Models;
using Microsoft.EntityFrameworkCore;

namespace COMP2139_GBC_TRAVEL.Controllers;

public class HomeController : Controller
{
    // private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        ViewBag.FeaturedFlights = /*await #1#_context.Flights
            .AsNoTracking()
            .OrderBy(f => f.Price)
            .Take(5)
            .ToListAsync();

        ViewBag.FeaturedHotels = /*await#1# _context.Hotels
            .AsNoTracking()
            .OrderBy(h => h.PricePerNight)
            .Take(5)
            .ToListAsync();

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}*/
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using COMP2139_GBC_TRAVEL.Models;

namespace COMP2139_GBC_TRAVEL.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}