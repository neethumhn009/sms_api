using SMSystem.Entity.Models.Shared;


namespace SMSystem.Entity.ModelDTO.StudentDTO;

public record class GetStudentsClassInSchoolDto(
    int StudentId,
    int? RollNumber,
    string FirstName,
    string MiddleName,
    string LastName,
    Gender? Gender,
    DateOnly? DateOfBirth,
    int? ClassId,
    string ClassName,
    int? DivisionId,
    string DivisionName,
    string ParentFirstName,
    string ParentMiddleName,
    string ParentLastName,
    string PhoneNumber,
    string Admissionprefix,
    string AdmissionNumber,
    DateTime? AdmissionDate,
    string? Email,
    string? Mobile,
    string MedicationStatus,
    string? ProfileImageName,
    bool? BirthdayToday,
    string? SortOptionUsed,
    AttendanceStatus? AttendanceStatus,
    string? HouseName,
    string? HouseColor

    // string? Reason
);
