using StudentManagement.Models;

namespace StudentManagement.ModelsDTO
{
    public class CreateStudentDTO
    {

        public string AdmissionNumber { get; set; } = string.Empty;
        public DateTime AdminssionDate { get; set; } = DateTime.Now;
        public string FirstName { get; set; } = string.Empty;
        public string MiddelName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string Address { get; set; } = string.Empty;
        public string MobileNumber { get; set; } = string.Empty;
        public string PreviousSchool { get; set; } = string.Empty;
    }
}
