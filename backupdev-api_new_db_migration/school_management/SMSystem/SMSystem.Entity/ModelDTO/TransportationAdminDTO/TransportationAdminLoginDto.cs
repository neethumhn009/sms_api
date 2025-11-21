using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.TransportationAdminDTO;

public class TransportationAdminLoginDto
{
    [Required(ErrorMessage = "Email Can't be null")]
    public required string Email { get; set; }
    
    [Required(ErrorMessage = "Password Can't be null")]
    [PasswordPropertyText]
    public required string Password { get; set; }
}
