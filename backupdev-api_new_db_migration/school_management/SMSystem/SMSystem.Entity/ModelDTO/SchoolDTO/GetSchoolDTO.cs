using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace SMSystem.Entity.ModelDTO.SchoolDTO
{
    public class GetSchoolDTO
    {
        public int Id { get; set; }

        public string? SchoolName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? country { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Address { get; set; }
        public string? PinCode { get; set; }
        public string? Weekends { get; set; }
        public string? Logo { get; set; }
        public string? AdmissionNumberPrefix { get; set; }
        public long AdmissionStartingNumber { get; set; }
        public string? StudentPrefix { get; set; }
        public string? TeacherPrefix { get; set; }
        public string? StaffPrefix { get; set; }
        public int NumberOfDigit { get; set; }
        public string? StudentStartingNumber { get; set; }
        public string? TeacherStartingNumber { get; set; }
        public string? StaffStartingNumber { get; set; }
        public string? GeoMethod { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public schooltype? schooltype { get; set; }

        public lowestgradeoffered? lowestgradeoffered { get; set; }
       
        public highestgradeoffered? highestgradeoffered { get; set; }
      
        public curriculum? curriculum { get; set; }
       
        public string? principalname { get; set; }
       
        public string? principallastname { get; set; }

                public string? principalEmail { get; set; }

        public string? principalphone { get; set; }
        public string? schoolwebsite { get; set; }


        public string? schoolfound { get; set; }
       

        public string? studentcapacity { get; set; }
        public string? Numberofteachers { get; set; }

        public string? currentenrollment { get; set; }


    }
}
