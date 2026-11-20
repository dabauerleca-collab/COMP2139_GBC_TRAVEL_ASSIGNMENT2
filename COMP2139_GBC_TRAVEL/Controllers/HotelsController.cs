using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using COMP2139_GBC_TRAVEL.Data;

namespace COMP2139_GBC_TRAVEL.Controllers;

public class HotelsController : Controller
{
    private readonly TravelDbContext _context;

    public HotelsController(TravelDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(
        string? city,
        int? starRating,
        decimal? maxPrice,
        string? sortOrder)
    {
        var hotels = _context.Hotels.AsQueryable();

        // Search / Filters
        if (!string.IsNullOrWhiteSpace(city))
        {
            hotels = hotels.Where(h => h.City.Contains(city));
        }

        if (starRating.HasValue)
        {
            hotels = hotels.Where(h => h.StarRating == starRating.Value);
        }

        if (maxPrice.HasValue)
        {
            hotels = hotels.Where(h => h.PricePerNight <= maxPrice.Value);
        }

        // Sorting
        /*var hotelList = await hotels.ToListAsync();
        hotels = sortOrder switch
        {
            "priceLow" => hotels.OrderBy(h => h.PricePerNight),
            "priceHigh" => hotels.OrderByDescending(h => h.PricePerNight),
            "ratingHigh" => hotels.OrderByDescending(h => h.StarRating),
            _ => hotels.OrderBy(h => h.Name)
        };*/
        // Retrieve filtered hotels from the database
        var hotelList = await hotels.ToListAsync();
        // Sorting (performed in memory)
        hotelList = sortOrder switch
        {
            "priceLow" => hotelList.OrderBy(h => h.PricePerNight).ToList(),
            "priceHigh" => hotelList.OrderByDescending(h => h.PricePerNight).ToList(),
            "ratingHigh" => hotelList.OrderByDescending(h => h.StarRating).ToList(),
            _ => hotelList.OrderBy(h => h.Name).ToList()
        };

        // Keep search values in the form
        ViewBag.City = city;
        ViewBag.StarRating = starRating;
        ViewBag.MaxPrice = maxPrice;
        ViewBag.SortOrder = sortOrder;

        //return View(await hotels.ToListAsync());
        return View(hotelList);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var hotel = await _context.Hotels
            .FirstOrDefaultAsync(h => h.Id == id);

        if (hotel == null)
        {
            return NotFound();
        }

        return View(hotel);
    }
}
