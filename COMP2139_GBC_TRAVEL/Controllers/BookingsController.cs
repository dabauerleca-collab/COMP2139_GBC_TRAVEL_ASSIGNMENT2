
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using COMP2139_GBC_TRAVEL.Data;
using COMP2139_GBC_TRAVEL.Models;

namespace COMP2139_GBC_TRAVEL.Controllers;

[Authorize]
public class BookingsController : Controller
{
    private readonly TravelDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<BookingsController> _logger;

    public BookingsController(
        TravelDbContext context,
        UserManager<ApplicationUser> userManager,
        ILogger<BookingsController> logger)
    {
        _context = context;
        _userManager = userManager;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Create(string serviceType, int id)
    {
        var booking = new Booking
        {
            ServiceType = serviceType,
            Quantity = 1,
            StartDate = DateTime.Today,
            Duration = 1
        };

        if (!await LoadService(booking, id))
            return NotFound();

        if (serviceType == "Flight")
        {
            booking.StartDate = booking.Flight!.DepartureDate;
            booking.Duration = null;
        }

        return View(booking);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        string serviceType,
        int id,
        int quantity,
        DateTime startDate,
        int? duration)
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Challenge();

        var booking = new Booking
        {
            UserId = userId,
            ServiceType = serviceType,
            Quantity = quantity,
            StartDate = startDate,
            Duration = duration,
            BookingDate = DateTime.UtcNow
        };

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        if (!await LoadService(booking, id))
            return NotFound();

        if (quantity < 1 || quantity > 100)
        {
            ModelState.AddModelError(
                "Quantity",
                "Please enter a quantity between 1 and 100.");
        }

        if (serviceType != "Flight")
        {
            if (startDate.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    "StartDate",
                    "The start date cannot be in the past.");
            }

            if (!duration.HasValue || duration < 1 || duration > 365)
            {
                ModelState.AddModelError(
                    "Duration",
                    "Please enter a duration between 1 and 365.");
            }
        }

        switch (serviceType)
        {
            case "Flight":
                var flight = booking.Flight!;

                booking.StartDate = flight.DepartureDate;
                booking.Duration = null;
                booking.TotalPrice = flight.Price * quantity;

                if (flight.DepartureDate <= DateTime.UtcNow)
                {
                    ModelState.AddModelError(
                        "",
                        "This flight has already departed.");
                }

                if (quantity > flight.SeatsAvailable)
                {
                    ModelState.AddModelError(
                        "Quantity",
                        "Not enough seats available.");
                }

                break;

            case "Hotel":
                var hotel = booking.Hotel!;

                booking.TotalPrice =
                    hotel.PricePerNight * quantity * (duration ?? 0);

                if (quantity > hotel.RoomsAvailable)
                {
                    ModelState.AddModelError(
                        "Quantity",
                        "Not enough rooms available.");
                }

                break;

            case "CarRental":
                var car = booking.CarRental!;

                booking.TotalPrice =
                    car.PricePerDay * quantity * (duration ?? 0);

                if (quantity > car.CarsAvailable)
                {
                    ModelState.AddModelError(
                        "Quantity",
                        "Not enough cars available.");
                }

                break;

            default:
                return BadRequest();
        }

        if (!ModelState.IsValid)
            return View(booking);

        try
        {
            switch (serviceType)
            {
                case "Flight":
                    booking.Flight!.SeatsAvailable -= quantity;
                    break;

                case "Hotel":
                    booking.Hotel!.RoomsAvailable -= quantity;
                    break;

                case "CarRental":
                    booking.CarRental!.CarsAvailable -= quantity;
                    break;
            }

            _context.Bookings.Add(booking);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            _logger.LogInformation(
                "Booking {BookingId} created by user {UserId}",
                booking.Id,
                userId);

            TempData["Success"] =
                "Booking completed successfully!";

            return RedirectToAction(
                nameof(Confirmation),
                new { id = booking.Id });
        }
        catch (DbUpdateException ex)
        {
            await transaction.RollbackAsync();

            _logger.LogError(
                ex,
                "Error creating booking for user {UserId}",
                userId);

            _context.ChangeTracker.Clear();

            await LoadService(booking, id);

            ModelState.AddModelError(
                "",
                "Unable to complete your booking. Please try again.");

            return View(booking);
        }
    }

    [HttpGet("Bookings/Confirmation/{id:int}")]
    public async Task<IActionResult> Confirmation(int id)
    {
        var userId = _userManager.GetUserId(User);

        var booking = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Flight)
            .Include(b => b.Hotel)
            .Include(b => b.CarRental)
            .FirstOrDefaultAsync(
                b => b.Id == id && b.UserId == userId);

        if (booking == null)
            return NotFound();

        return View(booking);
    }

    [HttpGet]
    public async Task<IActionResult> MyBookings()
    {
        var userId = _userManager.GetUserId(User);

        var bookings = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Flight)
            .Include(b => b.Hotel)
            .Include(b => b.CarRental)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.BookingDate)
            .ToListAsync();

        return View(bookings);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Challenge();

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var booking = await _context.Bookings
            .Include(b => b.Flight)
            .Include(b => b.Hotel)
            .Include(b => b.CarRental)
            .FirstOrDefaultAsync(
                b => b.Id == id && b.UserId == userId);

        if (booking == null)
            return NotFound();

        try
        {
            switch (booking.ServiceType)
            {
                case "Flight":
                    if (booking.Flight == null)
                        return NotFound();

                    booking.Flight.SeatsAvailable += booking.Quantity;
                    break;

                case "Hotel":
                    if (booking.Hotel == null)
                        return NotFound();

                    booking.Hotel.RoomsAvailable += booking.Quantity;
                    break;

                case "CarRental":
                    if (booking.CarRental == null)
                        return NotFound();

                    booking.CarRental.CarsAvailable += booking.Quantity;
                    break;

                default:
                    return BadRequest();
            }

            _context.Bookings.Remove(booking);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["Success"] =
                "Booking cancelled and inventory restored successfully!";

            _logger.LogInformation(
                "Booking {BookingId} cancelled by user {UserId}",
                id,
                userId);

            return RedirectToAction(nameof(MyBookings));
        }
        catch (DbUpdateException ex)
        {
            await transaction.RollbackAsync();

            _logger.LogError(
                ex,
                "Error cancelling booking {BookingId}",
                id);

            TempData["Error"] =
                "Unable to cancel booking. Please try again.";

            return RedirectToAction(nameof(MyBookings));
        }
    }

    private async Task<bool> LoadService(Booking booking, int id)
    {
        ViewBag.ServiceId = id;

        switch (booking.ServiceType)
        {
            case "Flight":
                booking.Flight =
                    await _context.Flights.FindAsync(id);

                if (booking.Flight == null)
                    return false;

                booking.FlightId = id;

                ViewBag.ServiceName =
                    booking.Flight.Airline + " " +
                    booking.Flight.FlightNumber;

                ViewBag.Price = booking.Flight.Price;
                ViewBag.Available = booking.Flight.SeatsAvailable;

                return true;

            case "Hotel":
                booking.Hotel =
                    await _context.Hotels.FindAsync(id);

                if (booking.Hotel == null)
                    return false;

                booking.HotelId = id;

                ViewBag.ServiceName = booking.Hotel.Name;
                ViewBag.Price = booking.Hotel.PricePerNight;
                ViewBag.Available = booking.Hotel.RoomsAvailable;

                return true;

            case "CarRental":
                booking.CarRental =
                    await _context.CarRentals.FindAsync(id);

                if (booking.CarRental == null)
                    return false;

                booking.CarRentalId = id;

                ViewBag.ServiceName =
                    booking.CarRental.Company + " " +
                    booking.CarRental.Model;

                ViewBag.Price = booking.CarRental.PricePerDay;
                ViewBag.Available = booking.CarRental.CarsAvailable;

                return true;

            default:
                return false;
        }
    }
}
