/*using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace COMP2139_GBC_TRAVEL.Models;

public class Hotel
{
    public int HotelId { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Hotel name must be between 3 and 100 characters.")]
    public required string Name { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Location name must be between 3 and 100 characters.")]
    public required string Location { get; set; }

    [Range(1, 5)]
    public int StarRating { get; set; }

    [Required(ErrorMessage = "Price is required.")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, 100000.00, ErrorMessage = "Price must be a positive amount")]
    public decimal PricePerNight { get; set; }

    [Range(0, 100, ErrorMessage = "Available rooms must be between 0 and 100.")]
    public int RoomsAvailable { get; set; }

    [StringLength(200, MinimumLength = 3, ErrorMessage = "Amenities cannot exceed 200 characters.")]
    public required string Amenities { get; set; }

}*/
using System.ComponentModel.DataAnnotations;

namespace COMP2139_GBC_TRAVEL.Models;

public class Hotel
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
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