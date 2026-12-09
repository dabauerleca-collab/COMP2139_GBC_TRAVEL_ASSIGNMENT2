using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using COMP2139_GBC_TRAVEL.Models;

namespace COMP2139_GBC_TRAVEL.Data;

public class TravelDbContext : IdentityDbContext<ApplicationUser>
{
    public TravelDbContext(DbContextOptions<TravelDbContext> options)
        : base(options)
    {
    }

    public DbSet<Flight> Flights { get; set; }
    public DbSet<Hotel> Hotels { get; set; }
    public DbSet<CarRental> CarRentals { get; set; }
    public DbSet<Booking> Bookings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.User)
            .WithMany()
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Flight)
            .WithMany()
            .HasForeignKey(b => b.FlightId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Hotel)
            .WithMany()
            .HasForeignKey(b => b.HotelId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.CarRental)
            .WithMany()
            .HasForeignKey(b => b.CarRentalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Flight>().HasData(
            new Flight
            {
                Id = 1,
                Airline = "Air Canada",
                FlightNumber = "AC101",
                Origin = "Toronto",
                Destination = "Vancouver",
                DepartureDate = new DateTime(2027, 1, 10, 8, 0, 0, DateTimeKind.Utc),
                ArrivalDate = new DateTime(2027, 1, 10, 10, 15, 0, DateTimeKind.Utc),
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
                DepartureDate = new DateTime(2027, 1, 12, 10, 30, 0, DateTimeKind.Utc),
                ArrivalDate = new DateTime(2027, 1, 12, 12, 45, 0, DateTimeKind.Utc),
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
                DepartureDate = new DateTime(2027, 1, 15, 13, 0, 0, DateTimeKind.Utc),
                ArrivalDate = new DateTime(2027, 1, 15, 14, 20, 0, DateTimeKind.Utc),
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
                DepartureDate = new DateTime(2027, 1, 18, 15, 30, 0, DateTimeKind.Utc),
                ArrivalDate = new DateTime(2027, 1, 18, 16, 35, 0, DateTimeKind.Utc),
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
                DepartureDate = new DateTime(2027, 1, 20, 18, 0, 0, DateTimeKind.Utc),
                ArrivalDate = new DateTime(2027, 1, 20, 20, 10, 0, DateTimeKind.Utc),
                Price = 300,
                SeatsAvailable = 31
            }
        );

        modelBuilder.Entity<Hotel>().HasData(
            new Hotel
            {
                Id = 1,
                Name = "Maple Leaf Hotel",
                City = "Toronto",
                Country = "Canada",
                StarRating = 4,
                PricePerNight = 230,
                RoomsAvailable = 18,
                Amenities = "Free Wi-Fi, Pool, Fitness Centre, Restaurant, Parking"
            },
            new Hotel
            {
                Id = 2,
                Name = "Pacific View Hotel",
                City = "Vancouver",
                Country = "Canada",
                StarRating = 5,
                PricePerNight = 375,
                RoomsAvailable = 12,
                Amenities = "Free Wi-Fi, Ocean View, Spa, Pool, Restaurant, Parking"
            },
            new Hotel
            {
                Id = 3,
                Name = "Mountain Lodge",
                City = "Calgary",
                Country = "Canada",
                StarRating = 4,
                PricePerNight = 205,
                RoomsAvailable = 22,
                Amenities = "Free Wi-Fi, Parking, Fitness Centre, Breakfast, Mountain View"
            },
            new Hotel
            {
                Id = 4,
                Name = "Old Montreal Inn",
                City = "Montreal",
                Country = "Canada",
                StarRating = 3,
                PricePerNight = 175,
                RoomsAvailable = 15,
                Amenities = "Free Wi-Fi, Breakfast, Restaurant, Parking"
            },
            new Hotel
            {
                Id = 5,
                Name = "Harbour Hotel",
                City = "Halifax",
                Country = "Canada",
                StarRating = 4,
                PricePerNight = 215,
                RoomsAvailable = 20,
                Amenities = "Free Wi-Fi, Harbour View, Fitness Centre, Restaurant, Breakfast"
            }
        );

        modelBuilder.Entity<CarRental>().HasData(
            new CarRental
            {
                Id = 1,
                Company = "Enterprise",
                Model = "Toyota Corolla",
                CarType = "Economy",
                PickupLocation = "Toronto",
                PricePerDay = 45.00m,
                CarsAvailable = 10
            },
            new CarRental
            {
                Id = 2,
                Company = "Hertz",
                Model = "Honda Civic",
                CarType = "Compact",
                PickupLocation = "Vancouver",
                PricePerDay = 55.00m,
                CarsAvailable = 8
            },
            new CarRental
            {
                Id = 3,
                Company = "Avis",
                Model = "Toyota RAV4",
                CarType = "SUV",
                PickupLocation = "Calgary",
                PricePerDay = 85.00m,
                CarsAvailable = 6
            },
            new CarRental
            {
                Id = 4,
                Company = "Budget",
                Model = "Hyundai Elantra",
                CarType = "Sedan",
                PickupLocation = "Montreal",
                PricePerDay = 50.00m,
                CarsAvailable = 12
            },
            new CarRental
            {
                Id = 5,
                Company = "National",
                Model = "Ford Explorer",
                CarType = "SUV",
                PickupLocation = "Halifax",
                PricePerDay = 95.00m,
                CarsAvailable = 5
            }
        );
    }
}