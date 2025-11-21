using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class SMSPaymentLog:BaseTimeEntry
    {
        [Key]
        public int Id { get; set; }
        public string? PaymentCaptureId { get; set; }
        public decimal Amount { get; set; }
        public string? PaymentMethod { get; set; }
        public int SMSQuantity { get; set; }
        public int? SchoolId { get; set; }
        public virtual School School { get; set; }
        public int? AcademicyearId { get; set; }
        public virtual AcademicYear AcademicYear { get; set; }
    }
}
