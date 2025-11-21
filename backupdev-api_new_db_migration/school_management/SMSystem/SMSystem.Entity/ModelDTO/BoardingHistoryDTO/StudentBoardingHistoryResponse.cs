namespace SMSystem.Entity.ModelDTO.BoardingHistoryDTO;

public record class StudentBoardingHistoryResponse
{
    public string StudentName { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public List<GetStudentBoardingHistoryDto> DropHistory { get; set; } = new();
}
public record class GetStudentBoardingHistoryDto(
    DateOnly TravelDate,
    TimeOnly? FirstBoardingTime,
    string FirstBoardingLocation,
    TimeOnly? SecondBoardingTime,
    string SecondBoardingLocation,
    string RouteCode,
    string FleetCode
);