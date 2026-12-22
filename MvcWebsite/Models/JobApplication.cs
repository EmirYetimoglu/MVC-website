using System.ComponentModel.DataAnnotations;
using MvcWebsite.Validation;

namespace MvcWebsite.Models;

public class JobApplication : IValidatableObject
{
    public static readonly string[] CountryOptions = { "Turkey", "Germany", "Italy", "France", "Other" };

    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter your first name.")]
    [StringLength(50)]
    [Display(Name = "First name")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Please enter your last name.")]
    [StringLength(50)]
    [Display(Name = "Last name")]
    public string LastName { get; set; } = "";

    [Required(ErrorMessage = "Please enter the job title you're applying for.")]
    [StringLength(80)]
    [Display(Name = "Job title")]
    public string JobTitle { get; set; } = "";

    [Required(ErrorMessage = "Please enter your desired salary.")]
    [Range(typeof(decimal), "1", "10000000", ErrorMessage = "Please enter a salary between 1 and 10,000,000.")]
    [Display(Name = "Desired monthly salary (₺)")]
    public decimal? DesiredSalary { get; set; }

    [Required(ErrorMessage = "Please enter your email.")]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = "";

    [StringLength(300)]
    [DataType(DataType.MultilineText)]
    public string? Address { get; set; }

    [Required(ErrorMessage = "Please enter your date of birth.")]
    [DataType(DataType.Date)]
    [Display(Name = "Date of birth")]
    public DateTime? DateOfBirth { get; set; }

    [Required(ErrorMessage = "Please choose a country.")]
    [StringLength(30)]
    public string Country { get; set; } = "";

    [MustBeTrue(ErrorMessage = "You must accept the terms of use.")]
    [Display(Name = "I agree to the terms of use")]
    public bool AcceptTerms { get; set; }

    [MustBeTrue(ErrorMessage = "Please confirm that the information is correct.")]
    [Display(Name = "I confirm that the information I gave is true and correct")]
    public bool ConfirmAccuracy { get; set; }

    [Display(Name = "Submitted")]
    public DateTime SubmittedAt { get; set; }

    public string FullName => $"{FirstName} {LastName}";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DateOfBirth is { } dob)
        {
            if (dob > DateTime.Today)
            {
                yield return new ValidationResult("Date of birth can't be in the future.", new[] { nameof(DateOfBirth) });
            }
            else if (dob.AddYears(18) > DateTime.Today)
            {
                yield return new ValidationResult("Applicants must be at least 18 years old.", new[] { nameof(DateOfBirth) });
            }
        }

        if (!string.IsNullOrEmpty(Country) && !CountryOptions.Contains(Country))
        {
            yield return new ValidationResult("Please choose a country from the list.", new[] { nameof(Country) });
        }
    }
}
