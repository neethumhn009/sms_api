namespace SMSystem.Entity.ModelDTO.BusMaintainsDTO;

public record class GetBusMaintainsDto(
    int Id,
    int? BusId,
    string? BusNumber,
    string? RegistrationNumber,
    string? Category,
    string ServiceTitle,
    DateOnly ServiceDate,
    TimeOnly? ServiceTime,
    string? Location,
    decimal? Price,
    string? FileName,
    int AcademicYearId,
    DateOnly AcademicYearStartDate,
    DateOnly AcademicYearEndDate

);
