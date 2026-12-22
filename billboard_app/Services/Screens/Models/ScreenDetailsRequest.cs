using System.ComponentModel.DataAnnotations;
using billboard_app.Data.Enums;

namespace billboard_app.Services.Screens.Models;

public class ScreenDetailsRequest : IValidatableObject
{
    [Required(ErrorMessage = "Screen name is required.")]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(300)]
    public string? Location { get; set; }

    [EnumDataType(
        typeof(ScreenOrientation),
        ErrorMessage = "Select a valid screen orientation.")]
    public ScreenOrientation Orientation { get; set; }
        = ScreenOrientation.Landscape;

    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "Resolution width must be positive.")]
    public int? ResolutionWidth { get; set; }

    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "Resolution height must be positive.")]
    public int? ResolutionHeight { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (ResolutionWidth.HasValue !=
            ResolutionHeight.HasValue)
        {
            yield return new ValidationResult(
                "Provide both resolution width and height, " +
                "or leave both empty.",
                new[]
                {
                    nameof(ResolutionWidth),
                    nameof(ResolutionHeight)
                });
        }
    }
}