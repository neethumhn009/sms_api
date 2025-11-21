using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.TermDTO
{
    public class AcademicTermDto
    {
        public int Id { get; set; }
        public int AcademicYearId { get; set; }
        public string AcademicYear { get; set; }
        public int SchoolId { get; set; }
        public string? School { get; set; }
        public string TermName { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public DateOnly DueDate { get; set; }
        public DateOnly OverDueDate { get; set; }
        public int DueDay { get; set; }
        public int GracePeriod { get; set; }
        public int Duration { get; set; }

    }
}
