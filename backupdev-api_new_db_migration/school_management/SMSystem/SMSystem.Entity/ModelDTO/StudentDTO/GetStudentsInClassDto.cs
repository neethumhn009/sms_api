using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.StudentDTO;

public record class GetStudentsInClassDto
(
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
    string ParentId,
    string ParentFirstName,
    string ParentMiddleName,
    string ParentLastName,
    string PhoneNumber,
    string Admissionprefix,
    string AdmissionNumber,
    DateTime? AdmissionDate,
    string?Email,
    string?Mobile
   
   
);
public record class GetStudentsInDto(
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
    string AdmissionPrefix,
    string AdmissionNumber,
    DateTime? AdmissionDate,
    string? Email,
    string? Mobile,

    // Only the parent with login required
    string? ParentId,
    string? ParentFirstName,
    string? ParentMiddleName,
    string? ParentLastName,
    string? ParentPhoneNumber,
    RelationShip? ParentRelationship,
    bool? ParentIsLoginRequired
);
