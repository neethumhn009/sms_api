namespace SMSystem.Entity.ModelDTO.LiveTrackingDTO;

public record class GetSelectedVehicleDetails
{

    public VehicleDetailsDto? VehicleDetails { get; set; }

    public GetDriverInformation? DriverInformation { get; set; }
    public GetCaretakerInformation? CaretakerInformation { get; set; }
    public BusRouteInformation? BusRouteInformation { get; set; }
    public List<GetStudentInformation>? StudentInformation { get; set; }

}


public record class VehicleDetailsDto
{
    public string? vehicleNumber { get; set; }
}

public record class GetDriverInformation
{
    public string? Name { get; set; }
    public string? LicenseNumber { get; set; }
    public DateOnly? LicenseExpiryDate { get; set; }
    public string? ContactNumber { get; set; }
}

public record class GetCaretakerInformation
{
    public string? Name { get; set; }
    public string? ContactNumber { get; set; }
}

public record class BusRouteInformation
{
    public string? RouteName { get; set; }
    public string? RouteNumber { get; set; }
    public List<BoardingPointsInformation>? BoardingPoints { get; set; }

}
public record class BoardingPointsInformation
{

    public string? BoardingPointName { get; set; }

}

public record class GetStudentInformation
{
    public string? Name { get; set; }
    public int? RollNumber { get; set; }
    public string? Class { get; set; }
    public string? Division { get; set; }

}