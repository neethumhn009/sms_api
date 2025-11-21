using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AdminDTO
{
    public class ForgotPasswordOtpRequestDto
    {
        [Required]
        public required string Email { get; set; } = string.Empty;
    }
}
