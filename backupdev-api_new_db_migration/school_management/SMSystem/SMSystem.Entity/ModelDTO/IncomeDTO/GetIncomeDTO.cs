using SMSystem.Entity.ModelDTO.AcademicYearDTO;
using SMSystem.Entity.ModelDTO.ClassDTO;
using SMSystem.Entity.ModelDTO.DivisionDTO;
using SMSystem.Entity.ModelDTO.FeeTypeDTO;
using SMSystem.Entity.ModelDTO.StudentDTO;

namespace SMSystem.Entity.ModelDTO.IncomeDTO
{
    public class GetIncomeDTO
    {
        public int IncomeId { get; set; }


        public int FeeTypeId { get; set; }
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public int StudentId { get; set; }
        public int AcademicYearId { get; set; }
        public StudentDTO Student { get; set; }

        public ClassDTO Class { get; set; }
        public DivisionDTO Division { get; set; }
        public FeeTypeDTO FeeType { get; set; }
        public AcademicYearDTO AcademicYear { get; set; }
        public string Status { get; set; }
        public string Comment { get; set; }


        public DateTime Date { get; set; }

        public class ClassDTO
        {
            public int ClassId { get; set; }
            public string Name { get; set; }
        }

        public class DivisionDTO
        {
            public int DivisionId { get; set; }
            public string Name { get; set; }
        }

        public class FeeTypeDTO
        {
            public int FeeTypeId { get; set; }
            public int? PaymentTypeId { get; set; }
            public string? PaymentTypeName { get; set; }
            public string? PaymentType { get; set; }

        }

        public class AcademicYearDTO
        {
            public int? AcademicYearId { get; set; }
            public DateOnly StartDate { get; set; }
            public DateOnly EndDate { get; set; }
        }

        public class StudentDTO
        {
            public string? StudentCodePrefix { get; set; }
            public string? StudentCodeNumber { get; set; }
            public string? FirstName { get; set; }
            public string? MiddleName { get; set; }
            public string? LastName { get; set; }

        }


    }
}
