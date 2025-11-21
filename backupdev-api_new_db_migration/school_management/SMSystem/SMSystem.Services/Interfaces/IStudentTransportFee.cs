using System;
using SMSystem.Entity.ModelDTO.StudentTransportFeeDTO;

namespace SMSystem.Services.Interfaces;

public interface IStudentTransportFee
{
    Task<IEnumerable<GetStudentsTransportFeeDto>> GetStudentTransportFeeAsync(int schoolId, int academicYearId);
    Task<string> UpdateTravelDistanceAsync(int studentId, int allocationId, decimal NewTravelDistance);
}
