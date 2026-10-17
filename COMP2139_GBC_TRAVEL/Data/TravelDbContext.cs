/*using COMP2139_GBC_TRAVEL.Models;
using Microsoft.EntityFrameworkCore;

namespace COMP2139_GBC_TRAVEL.Data;

public class TravelDbContext : DbContext
{
   public TravelDbContext(DbContextOptions<TravelDbContext> options) : base(options)
   {

   }
   public DbSet<Flight>  Flights { get; set; }
   
   public DbSet<Hotel>   Hotels { get; set; }
   
   protected override void OnModelCreating(ModelBuilder modelBuilder)
   {
      base.OnModelCreating(modelBuilder);
      
      modelBuilder.Entity<Flight>()
         .HasKey(f => f.FlightId);

      modelBuilder.Entity<Hotel>()
         .HasKey(h => h.HotelId);
      
      
      modelBuilder.Entity<Flight>().HasData(
         new Flight
         {
            FlightId = 1, AirlineName = "Air Canada", FlightNumber = "AC123", DepartureTime = DateTime.Parse("2026-10-02 08:15"),
            ArrivalTime = DateTime.Parse("2026-10-02 23:15"), AvailableSeats = 12, Destination = "Vancouver", Origin = "Toronto(XYZ)", Price = 349.00m
         },
         new Flight
         {
            FlightId = 2, AirlineName = "WestJet", FlightNumber = "AA23", DepartureTime = DateTime.Parse("2026-11-02 08:15"),
            ArrivalTime = DateTime.Parse("2026-11-04 23:15"), AvailableSeats = 9, Destination = "Vancouver", Origin = "Toronto(XYZ)", Price = 372.00m
         },
         new Flight
         {
            FlightId = 3, AirlineName = "Porter", FlightNumber = "AT150", DepartureTime = DateTime.Parse("2026-12-02 08:15"),
            ArrivalTime = DateTime.Parse("2026-12-02 23:15"), AvailableSeats = 3, Destination = "Vancouver", Origin = "Toronto(XYZ)", Price = 398.00m
         },
         new Flight
         {
            FlightId = 4, AirlineName = "Air Canada", FlightNumber = "BT203", DepartureTime = DateTime.Parse("2026-12-02 16:15"),
            ArrivalTime = DateTime.Parse("2026-12-18 23:15"), AvailableSeats = 11, Destination = "Vancouver", Origin = "Toronto(XYZ)", Price = 415.00m
         },
         new Flight{
            FlightId = 5, AirlineName = "Flair Airlines", FlightNumber = "MH508", DepartureTime = DateTime.Parse("2026-12-20 08:15"),
            ArrivalTime = DateTime.Parse("2026-12-24 23:15"), AvailableSeats = 5, Destination = "Calgary", Origin = "Toronto(XYZ)", Price = 129.00m
         });
      
      
      modelBuilder.Entity<Hotel>().HasData(
         new Hotel
         {
            HotelId = 1, Name = "Harbourfront Inn", Location = "Toronto", RoomsAvailable = 12, PricePerNight = 189,
            Amenities = "WiFi"
         },
         new Hotel
         {
            HotelId = 2, Name = "Holiday Inn", Location = "Vancouver", RoomsAvailable = 10, PricePerNight = 156,
            Amenities = "pool"
         },
         new Hotel
         {
            HotelId = 3, Name = "Hilton", Location = "Vancouver", RoomsAvailable = 08, PricePerNight = 224,
            Amenities = "Gym"
         },
         new Hotel
         {
            HotelId = 4, Name = "Best Western Hotels & Resorts", Location = "Vancouver", RoomsAvailable = 09, PricePerNight = 149,
            Amenities = "Free breakfast"
         },
         new Hotel
         {
            HotelId = 5, Name = "Days Inn", Location = "Calgary", RoomsAvailable = 13, PricePerNight = 81,
            Amenities = "parking"
         });
   }
}*/
using Microsoft.EntityFrameworkCore;
using COMP2139_GBC_TRAVEL.Models;

namespace COMP2139_GBC_TRAVEL.Data;

public class TravelDbContext : DbContext
{
    public TravelDbContext(DbContextOptions<TravelDbContext> options)
        : base(options)
    {
    }

    public DbSet<Flight> Flights { get; set; }
    public DbSet<Hotel> Hotels { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed 5 flights
        modelBuilder.Entity<Flight>().HasData(
            new Flight
            {
                Id = 1,
                Airline = "Air Canada",
                FlightNumber = "AC101",
                Origin = "Toronto",
                Destination = "Vancouver",
                DepartureDate = new DateTime(2026, 11, 10, 8, 0, 0),
                ArrivalDate = new DateTime(2026, 11, 10, 10, 15, 0),
                Price = 450,
                SeatsAvailable = 42
            },
            new Flight
            {
                Id = 2,
                Airline = "WestJet",
                FlightNumber = "WS205",
                Origin = "Toronto",
                Destination = "Calgary",
                DepartureDate = new DateTime(2026, 11, 12, 10, 30, 0),
                ArrivalDate = new DateTime(2026, 11, 12, 12, 45, 0),
                Price = 350,
                SeatsAvailable = 35
            },
            new Flight
            {
                Id = 3,
                Airline = "Air Canada",
                FlightNumber = "AC303",
                Origin = "Toronto",
                Destination = "Montreal",
                DepartureDate = new DateTime(2026, 11, 15, 13, 0, 0),
                ArrivalDate = new DateTime(2026, 11, 15, 14, 20, 0),
                Price = 220,
                SeatsAvailable = 28
            },
            new Flight
            {
                Id = 4,
                Airline = "Porter Airlines",
                FlightNumber = "PD410",
                Origin = "Toronto",
                Destination = "Ottawa",
                DepartureDate = new DateTime(2026, 11, 18, 15, 30, 0),
                ArrivalDate = new DateTime(2026, 11, 18, 16, 35, 0),
                Price = 180,
                SeatsAvailable = 20
            },
            new Flight
            {
                Id = 5,
                Airline = "WestJet",
                FlightNumber = "WS550",
                Origin = "Toronto",
                Destination = "Halifax",
                DepartureDate = new DateTime(2026, 11, 20, 18, 0, 0),
                ArrivalDate = new DateTime(2026, 11, 20, 20, 10, 0),
                Price = 300,
                SeatsAvailable = 31
            }
        );

        // Seed 5 hotels
        modelBuilder.Entity<Hotel>().HasData(
            new Hotel
            {
                Id = 1,
                Name = "Maple Leaf Hotel",
                City = "Toronto",
                Country = "Canada",
                StarRating = 4,
                PricePerNight = 220,
                RoomsAvailable = 15,
                Amenities = "Free Wi-Fi, Pool, Fitness Centre, Restaurant"
            },
            new Hotel
            {
                Id = 2,
                Name = "Pacific View Hotel",
                City = "Vancouver",
                Country = "Canada",
                StarRating = 5,
                PricePerNight = 350,
                RoomsAvailable = 10,
                Amenities = "Free Wi-Fi, Ocean View, Spa, Pool, Restaurant"
            },
            new Hotel
            {
                Id = 3,
                Name = "Mountain Lodge",
                City = "Calgary",
                Country = "Canada",
                StarRating = 4,
                PricePerNight = 190,
                RoomsAvailable = 20,
                Amenities = "Free Wi-Fi, Parking, Fitness Centre, Breakfast"
            },
            new Hotel
            {
                Id = 4,
                Name = "Old Montreal Inn",
                City = "Montreal",
                Country = "Canada",
                StarRating = 3,
                PricePerNight = 160,
                RoomsAvailable = 12,
                Amenities = "Free Wi-Fi, Breakfast, Restaurant"
            },
            new Hotel
            {
                Id = 5,
                Name = "Harbour Hotel",
                City = "Halifax",
                Country = "Canada",
                StarRating = 4,
                PricePerNight = 200,
                RoomsAvailable = 18,
                Amenities = "Free Wi-Fi, Harbour View, Fitness Centre, Restaurant"
            }
        );
    }
}
