
using COMP2139_GBC_TRAVEL.Data;
using COMP2139_GBC_TRAVEL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace COMP2139_GBC_TRAVEL.Controllers
{
    public class HotelsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HotelsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Hotels
        public async Task<IActionResult> Index()
        {
            var hotels = await _context.Hotels
                .AsNoTracking()
                .OrderBy(h => h.PricePerNight)
                .ToListAsync();

            return View(hotels);
        }

        // GET: /Hotels/Search
        public async Task<IActionResult> Search(
            string? location,
            int? minStarRating,
            int? roomsNeeded,
            decimal? minPrice,
            decimal? maxPrice,
            string? sortOrder)
        {
            var hotels = _context.Hotels
                .AsNoTracking()
                .AsQueryable();

            // Search by location
            if (!string.IsNullOrWhiteSpace(location))
            {
                hotels = hotels.Where(h =>
                    h.Location.Contains(location.Trim()));
            }

            // Filter by minimum star rating
            if (minStarRating.HasValue)
            {
                hotels = hotels.Where(h =>
                    h.StarRating >= minStarRating.Value);
            }

            // Filter by number of rooms required
            if (roomsNeeded.HasValue)
            {
                hotels = hotels.Where(h =>
                    h.RoomsAvailable >= roomsNeeded.Value);
            }

            // Filter by minimum price per night
            if (minPrice.HasValue)
            {
                hotels = hotels.Where(h =>
                    h.PricePerNight >= minPrice.Value);
            }

            // Filter by maximum price per night
            if (maxPrice.HasValue)
            {
                hotels = hotels.Where(h =>
                    h.PricePerNight <= maxPrice.Value);
            }

            // Sort results
            hotels = sortOrder switch
            {
                "price_desc" => hotels
                    .OrderByDescending(h => h.PricePerNight),

                "rating" => hotels
                    .OrderByDescending(h => h.StarRating),

                "name" => hotels
                    .OrderBy(h => h.Name),

                _ => hotels.OrderBy(h => h.PricePerNight)
            };

            // Preserve the search criteria
            ViewBag.Location = location;
            ViewBag.MinStarRating = minStarRating;
            ViewBag.RoomsNeeded = roomsNeeded;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.SortOrder = sortOrder;

            var results = await hotels.ToListAsync();

            if (results.Count == 0)
            {
                ViewBag.NoResults =
                    "No hotels match your search. Please try different search criteria.";
            }

            return View(results);
        }

        // GET: /Hotels/Details/1
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var hotel = await _context.Hotels
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.HotelId == id.Value);

            if (hotel == null)
            {
                return NotFound();
            }

            return View(hotel);
        }
    }
}
