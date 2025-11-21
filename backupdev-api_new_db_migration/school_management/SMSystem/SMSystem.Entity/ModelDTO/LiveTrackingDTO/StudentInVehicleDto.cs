using System;

namespace SMSystem.Entity.ModelDTO.LiveTrackingDTO
{
    /// <summary>
    /// DTO for student information in a vehicle with swipe tracking data
    /// </summary>
    public class StudentInVehicleDto
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? ProfileImageName { get; set; }
        public int? RollNo { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public string DivisionName { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public string RfidNumber { get; set; } = string.Empty;
        public StudentSwipeDataDto SwipedData { get; set; } = new();

        /// <summary>
        /// Full name of the student
        /// </summary>
        public string FullName => $"{FirstName} {MiddleName} {LastName}".Trim();

        /// <summary>
        /// Class and division combined
        /// </summary>
        public string ClassDivision => $"{ClassName} - {DivisionName}";

        /// <summary>
        /// Whether student has an RFID card assigned
        /// </summary>
        public bool HasRfidCard => !string.IsNullOrEmpty(RfidNumber);

        /// <summary>
        /// Whether student is currently present (swiped in)
        /// </summary>
        public bool IsPresent => SwipedData.IsSwiped;
    }
}