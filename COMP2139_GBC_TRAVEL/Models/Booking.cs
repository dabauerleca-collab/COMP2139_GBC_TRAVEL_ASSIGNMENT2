using System.ComponentModel.DataAnnotations;

namespace COMP2139_GBC_TRAVEL.Models;

public class Booking
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    [Required]
    [StringLength(20)]
    public string ServiceType { get; set; } = string.Empty;

    public int? FlightId { get; set; }

    public Flight? Flight { get; set; }

    public int? HotelId { get; set; }

    public Hotel? Hotel { get; set; }

    public int? CarRentalId { get; set; }

    public CarRental? CarRental { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; } = 1;

    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [Range(1, 365)]
    public int? Duration { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal TotalPrice { get; set; }

    public DateTime BookingDate { get; set; } = DateTime.UtcNow;
}