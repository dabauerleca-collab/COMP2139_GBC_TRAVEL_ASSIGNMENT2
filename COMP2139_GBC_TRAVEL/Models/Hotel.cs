using System.ComponentModel.DataAnnotations;

namespace COMP2139_GBC_TRAVEL.Models;

public class Hotel
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(100, ErrorMessage = "City name must be less than or equal to 100 characters")]
    public string City { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Country { get; set; } = string.Empty;

    [Range(1, 5)]
    public int StarRating { get; set; }

    [Range(0.01, 10000)]
    public decimal PricePerNight { get; set; }

    [Range(0, 1000)]
    public int RoomsAvailable { get; set; }

    [Required]
    [StringLength(500)]
    public string Amenities { get; set; } = string.Empty;
}