namespace SMSystem.Entity.ModelDTO.AdminTransportationViewDTO;

public record class GetAdminTransportationVehicleDetailsDto(
    
    string DriverId,
    string DrviverName,
    string DriverProfile,
    DateOnly DriverDOB,
    //string DriverLisenceNumber,
    DateOnly DriverLisenceExpiryDate,
    string CaretakerName,
    // string CaretakerPhoneNumber,
    string Route,
    string status,
    string VehicleNumber,
    string VehicleModel,
    int seatcapacity,
    List<string> Routes,
    List<AdminTransportViewStudentInBusDto> Students
);