using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.TermDTO
{
    public class CreateAcademicTermRequest
    {
        public int AcademicYearId { get; set; }
        public int SchoolId { get; set; }
        public required string TermName { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int DueDay { get; set; }
        public int GracePeriod { get; set; }
    }
}
