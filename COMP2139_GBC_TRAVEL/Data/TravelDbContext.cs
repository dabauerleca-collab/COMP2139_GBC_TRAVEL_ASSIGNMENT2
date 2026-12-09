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
                DepartureDate = new DateTime(2026, 11, 10, 8, 0, 0, DateTimeKind.Utc),
                ArrivalDate = new DateTime(2026, 11, 10, 10, 15, 0, DateTimeKind.Utc),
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
                DepartureDate = new DateTime(2026, 11, 12, 10, 30, 0, DateTimeKind.Utc),
                ArrivalDate = new DateTime(2026, 11, 12, 12, 45, 0, DateTimeKind.Utc),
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
                DepartureDate = new DateTime(2026, 11, 15, 13, 0, 0, DateTimeKind.Utc),
                ArrivalDate = new DateTime(2026, 11, 15, 14, 20, 0, DateTimeKind.Utc),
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
                DepartureDate = new DateTime(2026, 11, 18, 15, 30, 0, DateTimeKind.Utc),
                ArrivalDate = new DateTime(2026, 11, 18, 16, 35, 0, DateTimeKind.Utc),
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
                DepartureDate = new DateTime(2026, 11, 20, 18, 0, 0, DateTimeKind.Utc),
                ArrivalDate = new DateTime(2026, 11, 20, 20, 10, 0, DateTimeKind.Utc),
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

        // Seed 5 car rentals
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