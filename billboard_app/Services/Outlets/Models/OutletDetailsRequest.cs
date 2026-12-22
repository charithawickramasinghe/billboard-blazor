using System.ComponentModel.DataAnnotations;

namespace billboard_app.Services.Outlets.Models;

public class OutletDetailsRequest
{
    [Required(ErrorMessage = "Outlet name is required.")]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(150)]
    public string? ContactName { get; set; }

    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(256)]
    public string? Email { get; set; }

    [Phone(ErrorMessage = "Enter a valid phone number.")]
    [StringLength(50)]
    public string? PhoneNumber { get; set; }

    [StringLength(300)]
    public string? Address { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    [StringLength(20)]
    public string? PostalCode { get; set; }

    [StringLength(2)]
    [RegularExpression(
        @"^[A-Za-z]{2}$",
        ErrorMessage = "Enter a two-letter country code.")]
    public string? CountryCode { get; set; }

    [Required(ErrorMessage = "Timezone is required.")]
    [StringLength(100)]
    public string TimeZone { get; set; } = "UTC";

    [Range(0, int.MaxValue,
        ErrorMessage = "Maximum screens cannot be negative.")]
    public int MaxScreens { get; set; } = 1;
}