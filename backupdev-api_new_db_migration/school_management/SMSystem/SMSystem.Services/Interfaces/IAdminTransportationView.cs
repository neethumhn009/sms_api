using System;
using SMSystem.Entity.ModelDTO.AdminTransportationViewDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces;

public interface IAdminTransportationView
{

    Task<IEnumerable<GetAdminTransportationViewSummaryDto>> GetVehiclesAsync(int schoolId);
    Task<GetAdminTransportationVehicleDetailsDto?> GetVehiclesDetailsAsync(int schoolId, int vehicleId);
    Task<GetAdminTransportViewCountDto> GetAdminTransportViewCountAsync(int schoolId);
}
