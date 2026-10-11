using System.ComponentModel.DataAnnotations;

namespace COMP2139_GBC_TRAVEL.Models;

public class Hotels
{
    public int HotelId { get; set; }
    
    [Required]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Hotel name must be between 3 and 100 characters.")]
    public required string Name { get; set; }
    
    [Required]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Location name must be between 3 and 100 characters.")]
    public required string Location { get; set; }
    
}