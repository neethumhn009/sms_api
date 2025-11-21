using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeePaymentDTO
{
    public class CreateFeeOrderDTO
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "INR";
        public int StudentId { get; set; }
        public DateTime PaymentDate { get; set; }
        public PaymentMethod PaymentMethod { get; set; }

        // Rename the property to something different from the class
        public List<FeeAssignmentDto> Assignments { get; set; } = new();

        // Nested class renamed
        public class FeeAssignmentDto
        {
            public int? TutionAssignFeeId { get; set; }
            public int? OtherAssignFeeId { get; set; }
        }

    }
}
