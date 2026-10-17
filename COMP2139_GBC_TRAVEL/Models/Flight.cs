/*using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace COMP2139_GBC_TRAVEL.Models;

public class Flight
{
    public int FlightId { get; set; }

    [Required(ErrorMessage = "Airline name is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Airline name must be between 3 and 100 characters.")]
    public required string AirlineName { get; set; }

    [Required]
    [Range(1, 10, ErrorMessage = "Flight number must be between 1 and 10")]
    public string FlightNumber { get; set; }

    [Required(ErrorMessage = "Origin airport/city is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Origin airport city must be between 3 and 100 characters")]
    public required string Origin { get; set; }

    [Required(ErrorMessage = "Destination airport/city is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Destination airport city must be between 3 and 100 characters")]
    public required string Destination { get; set; }

    [Required(ErrorMessage = "Price is required.")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, 100000.00, ErrorMessage = "Price must be a positive amount")]
    public decimal Price { get; set; }

    [Range(0, 1000, ErrorMessage = "Available seats must be between 0 and 1000.")]
    public int AvailableSeats { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime DepartureTime { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime ArrivalTime { get; set; }

}*/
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