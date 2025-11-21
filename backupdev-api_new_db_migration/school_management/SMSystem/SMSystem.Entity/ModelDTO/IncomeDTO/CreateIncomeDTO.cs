using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SMSystem.Entity.ModelDTO.IncomeDTO
{
    public class CreateIncomeDTO
    {


        public int FeeTypeId { get; set; }
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public int StudentId { get; set; }
        public int AcademicYearId { get; set; }
        public DateTime Date { get; set; }
        public string? Status { get; set; }
        public string Comment { get; set; }

    }
}
