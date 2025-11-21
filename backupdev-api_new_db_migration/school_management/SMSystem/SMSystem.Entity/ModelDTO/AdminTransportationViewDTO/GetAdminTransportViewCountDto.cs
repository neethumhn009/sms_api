namespace SMSystem.Entity.ModelDTO.AdminTransportationViewDTO;

public record class GetAdminTransportViewCountDto
(
    int NumberOfDrivers,
    int NumberOfCareTakers,
    int NumberOfVehicles,
    int NumberOfStudents
);

public record class NumberOfDriverDto(
    int TotalCount,
    int ActiveCount,
    int InActiveCount
);

public record class NumberOfCaretakeDto(
    int TotalCount,
    int ActiveCount,
    int InActiveCount
);
public record class NumberOfVehicleDto(
    int TotalCount,
    int ActiveCount,
    int InActiveCount
);
public record class NumberOfStudentsDto(
    int TotalCount,
    int ActiveCount,
    int InActiveCount
);