namespace SMSystem.Entity.ModelDTO.LiveTrackingDTO;

public record class GetVehiclesLiveLocations(
    long DeviceId,
    int VechicleId,
    string VehicleRegistrationNumber,
    string VehicleNumber,
    decimal? Latitude,
    decimal? Longitude,
    string? StartPoint,
    string? StartCoordinates,
    string? StopPoint,
    string? StopCoordinates
// string? BusRouteInformation,
// List<VehiclsBoardingPoints> BoardingPoints
);

public record class VehiclsBoardingPoints{
    public string? BoardingPointName { get; set; }
    public string? BoardingPointType { get; set; }
}