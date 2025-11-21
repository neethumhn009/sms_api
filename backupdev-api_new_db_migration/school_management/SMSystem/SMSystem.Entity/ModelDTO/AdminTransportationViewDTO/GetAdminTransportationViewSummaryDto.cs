using System;

namespace SMSystem.Entity.ModelDTO.AdminTransportationViewDTO;

public record class GetAdminTransportationViewSummaryDto(

    int VehicleId,
    List<string?> Root,
    string VehicleNumber,
    string DriverName,
    string CaretakerName,
    TimeOnly inTime,
    TimeOnly OutTime,
    int SeatCapacity,
    string Status
);