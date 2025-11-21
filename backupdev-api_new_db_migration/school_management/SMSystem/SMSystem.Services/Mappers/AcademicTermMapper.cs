using SMSystem.Entity.ModelDTO.TermDTO;
using SMSystem.Entity.Models.FeeManagementModels;

namespace SMSystem.Services.Mappers
{
    public static class AcademicTermMapper
    {
        public static AcademicTerm ToEntity(CreateAcademicTermRequest request)
        {
            return new AcademicTerm
            {
                AcademicYearId = request.AcademicYearId,
                SchoolId = request.SchoolId,
                TermName = request.TermName,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                DueDay = request.DueDay,
                GracePeriod = request.GracePeriod,

            };
        }

        public static AcademicTerm ToEntity(UpdateAcademicTermRequest request)
        {
            return new AcademicTerm
            {
                Id = request.Id,
                AcademicYearId = request.AcademicYearId,
                SchoolId = request.SchoolId,
                TermName = request.TermName,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                DueDay = request.DueDay,
                GracePeriod = request.GracePeriod
            };
        }

        public static AcademicTermDto ToDto(AcademicTerm entity)
        {
            return new AcademicTermDto
            {
                Id = entity.Id,
                AcademicYearId = entity.AcademicYearId,
                AcademicYear = entity.AcademicYear.Description,
                SchoolId = entity.SchoolId,
                School = entity.School.SchoolName,
                TermName = entity.TermName,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                DueDate = entity.DueDate,
                OverDueDate = entity.OverDueDate,
                DueDay = entity.DueDay,
                GracePeriod = entity.GracePeriod,
                Duration = (entity.EndDate.ToDateTime(TimeOnly.MinValue)
                        - entity.StartDate.ToDateTime(TimeOnly.MinValue)).Days

            };
        }





        public static List<AcademicTermDto> ToDtoList(IEnumerable<AcademicTerm> entities)
        {
            return entities.Select(ToDto).ToList();
        }
    }
}
