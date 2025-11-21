using SMSystem.Entity.ModelDTO.BoardingDTO;
using SMSystem.Entity.ModelDTO.PickupPointDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface BoardingPointInterface
    {
        Task<List<BoardingPoint>> GetAllPickupPointAsync(int schoolId);
        Task<BoardingPoint?> GetPickupPointByIdAsync(int id);
        Task<BoardingPoint> CreatePickupPointAsync(BoardingPoint PickupPoint);
        Task<BoardingPoint?> UpdatePickupPointAsync(int Id, BoardingPoint PickupPoint);
        Task<BoardingPoint?> DeletePickupPointAsync(int PickupPointId);
        Task<IEnumerable<BoardingPoint>> SearchPickupPointAsync(BoardingPointSearchDTO searchDto);
    }
}
