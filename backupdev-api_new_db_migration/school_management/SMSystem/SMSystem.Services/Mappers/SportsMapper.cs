using SMSystem.Entity.ModelDTO.SportsDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Mappers
{
    public static class SportsMapper
    {
        public static GetSportsDTO ToGetSportsDTO(this Sport sportsModel)
        {
            return new GetSportsDTO
            {
                Id = sportsModel.Id,
                Name = sportsModel.Name
            };
        }

        public static Sport ToCreateSportsDTO(this CreateSportsDTO sportsModel)
        {
            return new Sport
            {
                SchoolId = sportsModel.schoolId,
                Name = sportsModel.Name
            };
        }
    }
}
