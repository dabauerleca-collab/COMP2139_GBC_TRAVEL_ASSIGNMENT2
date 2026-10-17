/*using COMP2139_GBC_TRAVEL.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace COMP2139_GBC_TRAVEL.Controllers
{
    public class FlightsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FlightsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Flights
        public async Task<IActionResult> Index()
        {
            var flights = await _context.Flights
                .AsNoTracking()
                .OrderBy(f => f.Price)
                .ToListAsync();

            return View(flights);
        }

        // GET: /Flights/Search
        public async Task<IActionResult> Search(
            string? origin,
            string? destination,
            DateTime? departureDate,
            decimal? minPrice,
            decimal? maxPrice,
            string? sortOrder)
        {
            var flights = _context.Flights
                .AsNoTracking()
                .AsQueryable();

            // Search by origin
            if (!string.IsNullOrWhiteSpace(origin))
            {
                flights = flights.Where(f =>
                    f.Origin.Contains(origin.Trim()));
            }

            // Search by destination
            if (!string.IsNullOrWhiteSpace(destination))
            {
                flights = flights.Where(f =>
                    f.Destination.Contains(destination.Trim()));
            }

            // Search by departure date
            if (departureDate.HasValue)
            {
                DateTime startDate = departureDate.Value.Date;
                DateTime endDate = startDate.AddDays(1);

                flights = flights.Where(f =>
                    f.DepartureTime >= startDate &&
                    f.DepartureTime < endDate);
            }

            // Filter by minimum price
            if (minPrice.HasValue)
            {
                flights = flights.Where(f =>
                    f.Price >= minPrice.Value);
            }

            // Filter by maximum price
            if (maxPrice.HasValue)
            {
                flights = flights.Where(f =>
                    f.Price <= maxPrice.Value);
            }

            // Sort results
            flights = sortOrder switch
            {
                "price_desc" => flights
                    .OrderByDescending(f => f.Price),

                "departure" => flights
                    .OrderBy(f => f.DepartureTime),

                "airline" => flights
                    .OrderBy(f => f.AirlineName),

                _ => flights.OrderBy(f => f.Price)
            };

            // Keep entered values visible in the search form
            ViewBag.Origin = origin;
            ViewBag.Destination = destination;
            ViewBag.DepartureDate =
                departureDate?.ToString("yyyy-MM-dd");
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.SortOrder = sortOrder;

            var results = await flights.ToListAsync();

            if (results.Count == 0)
            {
                ViewBag.NoResults =
                    "No flights match your search. Please try different search criteria.";
            }

            return View(results);
        }

        // GET: /Flights/Details/1
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var flight = await _context.Flights
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.FlightId == id.Value);

            if (flight == null)
            {
                return NotFound();
            }

            return View(flight);
        }
    }
}*/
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
            flights = flights.Where(f =>
                f.DepartureDate.Date == departureDate.Value.Date);
        }

        // Filter by maximum price
        if (maxPrice.HasValue)
        {
            flights = flights.Where(f => f.Price <= maxPrice.Value);
        }

        // Sorting
        if (sortOrder == "priceLow")
        {
            flights = flights.OrderBy(f => f.Price);
        }
        else if (sortOrder == "priceHigh")
        {
            flights = flights.OrderByDescending(f => f.Price);
        }
        else if (sortOrder == "date")
        {
            flights = flights.OrderBy(f => f.DepartureDate);
        }

        // Keep search/filter values visible after searching
        ViewBag.Origin = origin;
        ViewBag.Destination = destination;
        ViewBag.DepartureDate = departureDate?.ToString("yyyy-MM-dd");
        ViewBag.MaxPrice = maxPrice;
        ViewBag.SortOrder = sortOrder;

        return View(await flights.ToListAsync());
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

