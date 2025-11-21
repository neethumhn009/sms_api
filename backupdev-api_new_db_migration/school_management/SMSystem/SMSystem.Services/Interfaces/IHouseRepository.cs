using SMSystem.Entity.Common;
using SMSystem.Entity.ModelDTO.HouseDTO;

namespace SMSystem.Services.Interfaces
{
    public interface IHouseRepository
    {
        public Task<ApiResult<List<GetHouseResponse>>> GetAllHouseAsync(int schoolId, CancellationToken cancellationToken);
        public Task<ApiResult<GetHouseResponse>> GetHouseByIdAsync(int houseId, CancellationToken cancellationToken);

        public Task<ApiResult<GetHouseResponse>> CreateHouseAsync(CreateHouseRequest request, CancellationToken cancellationToken);
        public Task<ApiResult<GetHouseResponse>> UpdateHouseAsync(UpdateHouseRequest request, CancellationToken cancellationToken);
        public Task<ApiResult<string>> DeleteHouseAsync(int Id, CancellationToken cancellationToken);

        public Task<ApiResult<AssignHouseResponse>> AssigntoStudentAsync(AssignHouseRequest request, CancellationToken cancellationToken);

    }
}