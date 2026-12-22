using System.ComponentModel.DataAnnotations;

namespace MvcWebsite.Models;

public enum CarType
{
    Sedan,
    Hatchback,
    SUV,
    Truck
}

public class Car : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter the brand.")]
    [StringLength(60, MinimumLength = 2)]
    public string Brand { get; set; } = "";

    [Required(ErrorMessage = "Please enter the model.")]
    [StringLength(60)]
    public string Model { get; set; } = "";

    [Required(ErrorMessage = "Please choose a car type.")]
    [Display(Name = "Car type")]
    public CarType? CarType { get; set; }

    [Range(1950, 2100, ErrorMessage = "Please enter a year after 1950.")]
    public int Year { get; set; } = DateTime.Today.Year;

    [Required(ErrorMessage = "Please enter the price.")]
    [Range(typeof(decimal), "1", "100000000", ErrorMessage = "Price must be between 1 and 100,000,000.")]
    [Display(Name = "Price (₺)")]
    public decimal? Price { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Year > DateTime.Today.Year + 1)
        {
            yield return new ValidationResult("The model year can't be more than one year ahead.", new[] { nameof(Year) });
        }
    }
}
