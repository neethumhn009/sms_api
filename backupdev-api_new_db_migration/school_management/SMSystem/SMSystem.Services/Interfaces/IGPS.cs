using SMSystem.Entity.ModelDTO.GpsDTO;
using SMSystem.Entity.Models.TransportationModels;

namespace SMSystem.Services.Interfaces
{
    public interface IGPS
    {
        public Task<List<GetStudentLocationDto>> GetCurrentBusLocationByStudentAsync(int studentId);
        public Task<GPSData?> GetLatestGpsAsync();
        public Task<IEnumerable<GetSwipedGPSDto>> GetSwipedGpsDataAsync();


    }
}
