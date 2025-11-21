using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.FeeTypeDTO
{
    public class GetFeeTypeDTO
    {
        public int FeeTypeId { get; set; }
        public string? FeeName { get; set; }
        public AcademicYearDTO AcademicYear { get; set; }
        public FeeTypeTerm FeeTerm { get; set; }

        public class AcademicYearDTO
        {
            public int? AcademicYearId { get; set; }
            public DateOnly StartDate { get; set; }
            public DateOnly EndDate { get; set; }
        }

    }
}
