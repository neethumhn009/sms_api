using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using SMSystem.Entity.CustomValidations;
namespace SMSystem.Entity.ModelDTO.BusMaintainsDTO;

public record class CreateBusMaintainsDto
{
    [Required]
    [DisplayName("Bus Id")]
    [DefaultValue("")]
    public int BusId { get; set; }

    [Required]
    [StringLength(100, ErrorMessage = "Title cannot be longer than 100 characters.")]
    [RegularExpression(@"^(?!(.)\1*$)(?!^[\W_]+$)(?!^\d+$)(?!^\s+$)(?!^.{101,}$)[^\s].{0,98}[^\s]$",
    ErrorMessage = "Title cannot contain only repeated characters, symbols, numbers, or spaces.")]
    [DisplayName("Title")]
    [DefaultValue("Title")]

    public string ServiceTitle { get; set; } = string.Empty;


    [Required]
    [DataType(DataType.Date)]
    [DisplayName("Service Date")]
    [NoFutureDate]
    [DynamicPastDateRestrict(0,0,3)] // Allows current day + past 3 day. Format(year range, month range, day range)
    public DateOnly ServiceDate { get; set; }


    [DataType(DataType.Time)]
    [DisplayName("Service Time")]
    [DefaultValue("10:00:00")]
    public TimeOnly? ServiceTime { get; set; }

    [Range(0.01, 9999999.99, ErrorMessage = "Price must be a valid amount and cannot be excessively long.")]
    [DisplayName("Amount")]
    [DefaultValue("999.9")]
    public decimal? Price { get; set; }

    [Required]
    [StringLength(50, ErrorMessage = "Category cannot be longer than 50 characters")]
    [DisplayName("Service Category")]
    [DefaultValue("Fuel")]
    [RegularExpression("^(Fuel|Service)$", ErrorMessage = "Category must be either 'Fuel' or 'Service'")]
    public required string Category { get; set; }
    [StringLength(200, ErrorMessage = "Location cannot exceed 100 characters.")]
    [DisplayName("Service Location")]
    public string? Location { get; set; }

    public required int AcademicYearId { get; set; }
    [Required]
    public IFormFile? File { get; set; }

}
