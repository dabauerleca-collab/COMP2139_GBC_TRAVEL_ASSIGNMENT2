using COMP2139_GBC_TRAVEL.Models;
using Microsoft.EntityFrameworkCore;

namespace COMP2139_GBC_TRAVEL.Data;

public class ApplicationDbContext : DbContext
{
   public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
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
}
