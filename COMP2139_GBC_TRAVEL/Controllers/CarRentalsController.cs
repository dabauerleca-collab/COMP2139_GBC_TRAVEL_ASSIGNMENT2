using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using COMP2139_GBC_TRAVEL.Data;
using COMP2139_GBC_TRAVEL.Models;

namespace COMP2139_GBC_TRAVEL.Controllers;

public class CarRentalsController : Controller
{
    private readonly TravelDbContext _context;
    private readonly ILogger<CarRentalsController> _logger;

    public CarRentalsController(
        TravelDbContext context,
        ILogger<CarRentalsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // Display all car rentals and search results
    [HttpGet]
    public async Task<IActionResult> Index(
        string? pickupLocation,
        string? carType)
    {
        var carRentals = _context.CarRentals
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(pickupLocation))
        {
            carRentals = carRentals.Where(c =>
                c.PickupLocation.Contains(pickupLocation.Trim()));
        }

        if (!string.IsNullOrWhiteSpace(carType))
        {
            carRentals = carRentals.Where(c =>
                c.CarType.Contains(carType.Trim()));
        }

        ViewBag.PickupLocation = pickupLocation;
        ViewBag.CarType = carType;

        return View(await carRentals.ToListAsync());
    }

    // Display details of a selected car rental
    [HttpGet("CarRentals/Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var carRental = await _context.CarRentals
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (carRental == null)
        {
            _logger.LogWarning(
                "Car rental with ID {Id} was not found.", id);

            return NotFound();
        }

        return View(carRental);
    }
}