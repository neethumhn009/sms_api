using System;
using SMSystem.Entity.Common;
using SMSystem.Entity.ModelDTO.AttendanceDeviceDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface IRfidDeviceRepository
    {
        // Create
        Task<ApiResult<AttendanceDeviceResponse>> AddRfidDevice(AttendanceDeviceCreateRequest device, CancellationToken cancellationToken);

        // Read
        Task<ApiResult<AttendanceDeviceResponse>> GetRfidDeviceById(Guid id);
        Task<ApiResult<IEnumerable<AttendanceDeviceResponse>>> GetAllRfidDevices(int schoolId, CancellationToken cancellationToken);

        // Update
        Task<ApiResult<AttendanceDeviceResponse>> UpdateRfidDevice(AttendanceDeviceUpdateRequest device, CancellationToken cancellationToken);

        Task<ApiResult<AttendanceDeviceResponse>> UpdateRfidDeviceStatus(AttendanceDeviceStatusRequest device, CancellationToken cancellationToken);


    }
}