using System.ComponentModel.DataAnnotations;

namespace InsuranceQuote.Models;

public class Insuree
{
    public int Id { get; set; }

    [Required, Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Date), Display(Name = "Date of Birth")]
    public DateOnly DateOfBirth { get; set; }

    [Required, Range(1886, 2100), Display(Name = "Car Year")]
    public int CarYear { get; set; }

    [Required, Display(Name = "Car Make")]
    public string CarMake { get; set; } = string.Empty;

    [Required, Display(Name = "Car Model")]
    public string CarModel { get; set; } = string.Empty;

    [Range(0, int.MaxValue), Display(Name = "Speeding Tickets")]
    public int SpeedingTickets { get; set; }

    [Display(Name = "Ever had a DUI?")]
    public bool HasDui { get; set; }

    [Display(Name = "Full Coverage")]
    public bool IsFullCoverage { get; set; }

    [DataType(DataType.Currency)]
    public decimal Quote { get; set; }
}
