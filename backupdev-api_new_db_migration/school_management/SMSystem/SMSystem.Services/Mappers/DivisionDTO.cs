using SMSystem.Entity.ModelDTO.DivisionDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Mappers
{
    public static class DivisionDTO
    {
        public static Division ToCreateDivision(this CreateDivisionDTO divisionDTO)
        {
            return new Division
            {
                Name = divisionDTO.Name
            };
        }

        public static GetDivisionDTO ToGetDivision(this Division divisionDTO)
        {
            return new GetDivisionDTO
            {
                DivisionId = divisionDTO.DivisionId,
                Name = divisionDTO.Name,
                ClassId = divisionDTO.ClassId
            };
        }
    }
}
