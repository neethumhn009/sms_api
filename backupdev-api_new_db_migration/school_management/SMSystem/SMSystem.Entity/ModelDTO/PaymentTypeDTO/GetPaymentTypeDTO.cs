using SMSystem.Entity.ModelDTO.AcademicYearDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.PaymentTypeDTO
{
    public class GetPaymentTypeDTO
    {
        public int PaymentTypeId { get; set; }

        public string? Name { get; set; }

        public string? Type { get; set; }
        public GetAcademicYearDTO AcademicYear { get; set; }

    }
}
