using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AdminDTO
{
    public class VerifyOtpPhoneRequestDto
    {
        public string PhoneNumber { get; set; } = null!;
        public string Otp { get; set; } = null!;
    }
}
