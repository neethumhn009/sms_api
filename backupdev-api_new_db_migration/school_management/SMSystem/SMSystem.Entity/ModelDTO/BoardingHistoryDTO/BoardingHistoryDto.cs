namespace SMSystem.Entity.ModelDTO.BoardingHistoryDTO;

public record class BoardingHistoryDto(
    string StudentName,
    string className,
    string divisionName,
    DateOnly TravelDate,
    TimeOnly? FirstBoardingTime,
    string FirstBoardingLocation,
    TimeOnly? SecondBoardingTime,
    string SecondBoardingLocation,
    string RouteCode,
    string VehicleNumber,
    string VehicleRegistration,
    string VehicleModel
);