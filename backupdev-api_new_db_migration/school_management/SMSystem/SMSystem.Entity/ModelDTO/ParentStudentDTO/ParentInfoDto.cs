using SMSystem.Entity.Models.Shared;
using System;

namespace SMSystem.Entity.ModelDTO.ParentStudentDTO
{
    public class ParentInfoDto
    {
        public string? FatherFirstName { get; set; }
        public string? FatherLastName { get; set; }
        public string? FatherPhoneNumber { get; set; }
        public string? FatherEmail { get; set; }
        public string? FatherQualification { get; set; }
        public string? FatherProfession { get; set; }
        public string? FatherAadhaarCardNumber { get; set; }
        public string? fatherAnnualincome { get; set; }

        public string? MotherFirstName { get; set; }
        public string? MotherLastName { get; set; }
        public string? MotherPhoneNumber { get; set; }
        public string? MotherEmail { get; set; }
        public string? MotherQualification { get; set; }
        public string? MotherProfession { get; set; }
        public string? MotherAadhaarCardNumber { get; set; }
        public string? motherAnnualincome { get; set; }

        public string? GuardianFirstName { get; set; }
        public string? GuardianLastName { get; set; }
        public string? GuardianPhoneNumber { get; set; }
        public string? GuardianEmail { get; set; }
        public string? GuardianQualification { get; set; }
        public string? GuardianProfession { get; set; }
        public string? GuardianAadhaarCardNumber { get; set; }
        public string? relation { get; set; }  // Now a string
        public GuardianType? GuardianType { get; set; }
    }
}