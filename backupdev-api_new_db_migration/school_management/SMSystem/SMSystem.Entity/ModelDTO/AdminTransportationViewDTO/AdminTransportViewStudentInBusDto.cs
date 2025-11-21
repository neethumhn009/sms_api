namespace SMSystem.Entity.ModelDTO.AdminTransportationViewDTO;

public record class AdminTransportViewStudentInBusDto(
    string StudentId,
    string StudentName,
    string StudentClass,
    string StudentDivision,
    string StudentRollNumber,
    string StudentPhoneNumber,
    string StudentAddress,
    string StudentPickupPoint
);
