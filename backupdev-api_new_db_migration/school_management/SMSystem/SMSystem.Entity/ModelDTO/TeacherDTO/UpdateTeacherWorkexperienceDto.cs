using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using SMSystem.Entity.CustomValidations;
namespace SMSystem.Entity.ModelDTO.TeacherDTO;

public record class UpdateTeacherWorkexperienceDto
{
    [Required(ErrorMessage = "Institute name is required.")]
    public string Institute { get; set; } = null!;

    [Required(ErrorMessage = "Start date is required.")]
    [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
    [NoFutureDate]

    public DateOnly StartDate { get; set; }

    [Required(ErrorMessage = "End date is required.")]
    [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
    [NoFutureDate] // Custom validation attribute to ensure no future dates


    public DateOnly EndDate { get; set; }
    public IFormFile? Document { get; set; }




}
