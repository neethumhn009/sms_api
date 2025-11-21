using Newtonsoft.Json;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AcademicYearDTO
{
    public class GetStudentDetailsByAcademicYearResponseDTO
    {
        public string Name { get; set; }

        [JsonIgnore]
        public int? ClassId { get; set; }

        public string? Class { get; set; }

        [JsonIgnore]
        public int? DivisionId { get; set; }
        public string? Division { get; set; }
        public string? AdmissionNumber { get; set; }
        public int RollNumber { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string? Address { get; set; }
        public string? EmailId { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ClassTeacher { get; set; }

        [JsonIgnore]
        public int? SchoolId { get; set; }

        public IList<AwardsAndAchievementDto> AwardsAndAchievements { get; set; } = [];

        public IList<AcademicPerformanceDto> AcademicPerformances { get; set; } = [];

        public IList<PaymentDetailDto> PaymentDetails { get; set; } = [];

       
    }
}

public class AwardsAndAchievementDto
{
    public string Title { get; set; }
    public DateOnly Date { get; set; }
}

public class AcademicPerformanceDto
{
    public string? Exam { get; set; }
    public DateOnly? Date { get; set; }
    public int Marks { get; set; }
}

public class PaymentDetailDto
{
    public string Division { get; set; }
    public DateOnly DueDate { get; set; }
    public int Amount { get; set; }
    public string Status { get; set; }


}