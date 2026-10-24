using System.ComponentModel.DataAnnotations;

namespace COMP2139_GBC_TRAVEL.Models;

public class Flight
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Airline { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string FlightNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Origin { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Destination { get; set; } = string.Empty;

    [Required]
    public DateTime DepartureDate { get; set; }

    [Required]
    public DateTime ArrivalDate { get; set; }

    [Range(0.01, 10000)]
    public decimal Price { get; set; }

    [Range(0, 500)]
    public int SeatsAvailable { get; set; }
}