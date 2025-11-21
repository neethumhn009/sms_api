using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.ModelDTO.RouteBoardingPoint;

namespace SMSystem.Services.Interfaces
{
    public interface IRouteBoardingPointService
    {
        Task<IEnumerable<GetRouteBoardingPointDTO>> GetAllRouteBoardingPointsAsync(int routeId);
        Task<IEnumerable<GetRouteByBoardingPointDTO>> GetRouteBoardingPointsByBoardingPointIdAsync(int boardingPointId);
        Task<GetRouteBoardingPointDTO> GetRouteBoardingPointByIdAsync(int id);
        Task<GetRouteBoardingPointDTO> CreateRouteBoardingPointAsync(CreateRouteBoardingPointDTO dto);
        Task<GetRouteBoardingPointDTO> UpdateRouteBoardingPointAsync(int id, CreateRouteBoardingPointDTO dto);
        Task<bool> DeleteRouteBoardingPointAsync(int id);
    }
}
