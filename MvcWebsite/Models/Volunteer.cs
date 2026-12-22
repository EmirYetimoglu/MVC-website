using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcWebsite.Models;

public enum Availability
{
    [Display(Name = "Full-time")] FullTime,
    [Display(Name = "Part-time")] PartTime,
    [Display(Name = "Weekends only")] WeekendsOnly
}

public enum ContactMethod
{
    Email,
    Phone,
    SMS
}

public class Volunteer : IValidatableObject
{
    public static readonly string[] SkillOptions = { "Programming", "Marketing", "Fundraising", "Design", "Writing" };

    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(100)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Please enter your email.")]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Please enter your phone number.")]
    [Phone]
    [StringLength(20)]
    [Display(Name = "Phone number")]
    public string PhoneNumber { get; set; } = "";

    [StringLength(200)]
    public string? Address { get; set; }

    [Required(ErrorMessage = "Please enter your date of birth.")]
    [DataType(DataType.Date)]
    [Display(Name = "Date of birth")]
    public DateTime? DateOfBirth { get; set; }

    /// <summary>Selected skills stored as a comma-separated list.</summary>
    [StringLength(200)]
    public string Skills { get; set; } = "";

    [Required(ErrorMessage = "Please choose your availability.")]
    public Availability? Availability { get; set; }

    [Display(Name = "Preferred contact")]
    public ContactMethod PreferredContact { get; set; } = ContactMethod.Email;

    [Display(Name = "Registered")]
    public DateTime RegisteredAt { get; set; }

    /// <summary>Checkbox values posted by the form. Not stored; copied into <see cref="Skills"/>.</summary>
    [NotMapped]
    public List<string> SelectedSkills { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DateOfBirth is { } dob)
        {
            var today = DateTime.Today;
            if (dob > today)
            {
                yield return new ValidationResult("Date of birth can't be in the future.", new[] { nameof(DateOfBirth) });
            }
            else if (dob.AddYears(16) > today)
            {
                yield return new ValidationResult("Volunteers must be at least 16 years old.", new[] { nameof(DateOfBirth) });
            }
        }

        if (!SelectedSkills.Any(s => SkillOptions.Contains(s)))
        {
            yield return new ValidationResult("Choose at least one skill.", new[] { nameof(SelectedSkills) });
        }
    }
}
