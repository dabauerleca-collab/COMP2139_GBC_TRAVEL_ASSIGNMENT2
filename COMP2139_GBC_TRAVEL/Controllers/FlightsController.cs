using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using COMP2139_GBC_TRAVEL.Data;

namespace COMP2139_GBC_TRAVEL.Controllers;

public class FlightsController : Controller
{
    private readonly TravelDbContext _context;

    public FlightsController(TravelDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(
        string? origin,
        string? destination,
        DateTime? departureDate,
        decimal? maxPrice,
        string? sortOrder)
    {
        var flights = _context.Flights.AsQueryable();

        // Search by origin
        if (!string.IsNullOrWhiteSpace(origin))
        {
            flights = flights.Where(f => f.Origin.Contains(origin));
        }

        // Search by destination
        if (!string.IsNullOrWhiteSpace(destination))
        {
            flights = flights.Where(f => f.Destination.Contains(destination));
        }

        // Search by departure date
        if (departureDate.HasValue)
        {
            /*flights = flights.Where(f =>
                f.DepartureDate.Date == departureDate.Value.Date);*/
            var selectedDate = departureDate.Value.Date;

            var startDate = DateTime.SpecifyKind(
                selectedDate,
                DateTimeKind.Utc);

            var endDate = startDate.AddDays(1);

            flights = flights.Where(f =>
                f.DepartureDate >= startDate &&
                f.DepartureDate < endDate);
        }

        // Filter by maximum price
        if (maxPrice.HasValue)
        {
            flights = flights.Where(f => f.Price <= maxPrice.Value);
        }

        // Sorting
        var flightList = await flights.ToListAsync();
        if (sortOrder == "priceLow")
        {
            flightList = flightList.OrderBy(f => f.Price).ToList();
        }
        else if (sortOrder == "priceHigh")
        {
            flightList = flightList.OrderByDescending(f => f.Price).ToList();
        }
        else if (sortOrder == "date")
        {
            flightList = flightList.OrderBy(f => f.DepartureDate).ToList();
        }

        // Keep search/filter values visible after searching
        ViewBag.Origin = origin;
        ViewBag.Destination = destination;
        ViewBag.DepartureDate = departureDate?.ToString("yyyy-MM-dd");
        ViewBag.MaxPrice = maxPrice;
        ViewBag.SortOrder = sortOrder;

        //return View(await flights.ToListAsync());
        return View(flightList);
    }

    public async Task<IActionResult> Details(int? id)
    {
        
        if (id == null)
        {
            return NotFound();
        }

        var flight = await _context.Flights
            .FirstOrDefaultAsync(f => f.Id == id);

        if (flight == null)
        {
            return NotFound();
        }

        return View(flight);
    }
}

