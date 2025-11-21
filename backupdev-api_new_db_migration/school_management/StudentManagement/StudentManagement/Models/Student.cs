using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace StudentManagement.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        public string AdmissionNumber { get; set; } = string.Empty;
        public DateTime AdminssionDate { get; set; } = DateTime.Now;
        public int RollNumber { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string MiddelName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }

        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;

        public string MobileNumber { get; set; } = string.Empty;

        public string AlternativeMobileNumber { get; set; } = string.Empty;

        public string PreviousSchool { get; set; } = string.Empty;



    }
    public enum Gender
    {
        Male,
        Female,
        Others
    }
}
