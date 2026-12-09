
using Microsoft.AspNetCore.Authorization;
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

    // Search car rentals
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

    // Car rental details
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

    // Manage car rentals
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Manage()
    {
        return View(await _context.CarRentals
            .AsNoTracking()
            .ToListAsync());
    }

    // Create car rental
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Company,Model,CarType,PickupLocation,PricePerDay,CarsAvailable")]
        CarRental carRental)
    {
        if (!ModelState.IsValid)
        {
            return View(carRental);
        }

        _context.CarRentals.Add(carRental);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Car rental {Id} created.", carRental.Id);

        TempData["Success"] = "Car rental added successfully.";

        return RedirectToAction(nameof(Manage));
    }

    // Edit car rental
    [Authorize(Roles = "Admin")]
    [HttpGet("CarRentals/Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var carRental = await _context.CarRentals.FindAsync(id);

        if (carRental == null)
        {
            return NotFound();
        }

        return View(carRental);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("CarRentals/Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Company,Model,CarType,PickupLocation,PricePerDay,CarsAvailable")]
        CarRental carRental)
    {
        if (id != carRental.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(carRental);
        }

        var existingCar = await _context.CarRentals.FindAsync(id);

        if (existingCar == null)
        {
            return NotFound();
        }

        existingCar.Company = carRental.Company;
        existingCar.Model = carRental.Model;
        existingCar.CarType = carRental.CarType;
        existingCar.PickupLocation = carRental.PickupLocation;
        existingCar.PricePerDay = carRental.PricePerDay;
        existingCar.CarsAvailable = carRental.CarsAvailable;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Car rental {Id} updated.", id);

        TempData["Success"] = "Car rental updated successfully.";

        return RedirectToAction(nameof(Manage));
    }

    // Delete confirmation
    [Authorize(Roles = "Admin")]
    [HttpGet("CarRentals/Delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var carRental = await _context.CarRentals.FindAsync(id);

        if (carRental == null)
        {
            return NotFound();
        }

        return View(carRental);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("CarRentals/Delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var carRental = await _context.CarRentals.FindAsync(id);

        if (carRental == null)
        {
            return NotFound();
        }

        _context.CarRentals.Remove(carRental);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Car rental {Id} deleted.", id);

        TempData["Success"] = "Car rental deleted successfully.";

        return RedirectToAction(nameof(Manage));
    }
}
