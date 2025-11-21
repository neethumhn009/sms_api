using System.ComponentModel;

namespace SMSystem.Entity.ModelDTO.AcademicYearDTO
{
    public class UpdateAcademicYearDTO
    {
        public int SchoolId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int NumberofTerms { get; set; }
        public string Description { get; set; }
        [DefaultValue(false)]
        public bool IsActive { get; set; } = false;

        // Set as Current checkbox - default global filter
        [DefaultValue(false)]
        public bool SetAsCurrent { get; set; } = false;


    }
}
