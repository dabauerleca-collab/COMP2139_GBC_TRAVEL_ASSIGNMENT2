using System.ComponentModel.DataAnnotations;

namespace COMP2139_GBC_TRAVEL.Models;

public class CarRental
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Company { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Model { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string CarType { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string PickupLocation { get; set; } = string.Empty;

    [Range(0.01, 10000)]
    public decimal PricePerDay { get; set; }

    [Range(0, 1000)]
    public int CarsAvailable { get; set; }
}