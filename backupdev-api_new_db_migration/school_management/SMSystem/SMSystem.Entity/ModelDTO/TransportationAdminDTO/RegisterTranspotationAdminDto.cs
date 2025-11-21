using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.TransportationAdminDTO;

public class RegisterTranspotationAdminDto
{
    [Required(ErrorMessage = "First Name must present")]
    public required string FirstName { get; set; }
    public string? MiddleName { get; set; }
    [Required(ErrorMessage = "Last Name must present")]
    public required string LastName { get; set; }
    public string? PhoneNumber { get; set; }
    [Required(ErrorMessage = "Email must present")]
    public required string Email { get; set; }

    [Required(ErrorMessage = "Password must present")]
    [PasswordPropertyText]
    public required string Password { get; set; }

    [Required(ErrorMessage = "School Detail must present")]
    public required int SchoolId { get; set; }
}
