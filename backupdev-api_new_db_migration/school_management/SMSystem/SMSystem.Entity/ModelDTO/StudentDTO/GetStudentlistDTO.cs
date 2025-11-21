using SMSystem.Entity.ModelDTO.ClassDTO;
using SMSystem.Entity.ModelDTO.DivisionDTO;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentDTO
{
   public class GetStudentlistDTO
    {
        public int StudentId { get; set; }
        public string? StudentCodePrefix { get; set; }
        public string? StudentCodeNumber { get; set; }
        public string FirstName { get; set; } = null!;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = string.Empty;
        public string? AdmissionPrefix { get; set; }
        public string? AdmissionNumber { get; set; }
        public int? RollNo { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public Gender? Gender { get; set; }
        public string? Mobile { get; set; }
        public GetClassDTO Class { get; set; }
        public GetDivisionDTO Division { get; set; }
        //public List<GetStudentParentDto> Parents { get; set; }
        public string AttendanceStatus { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
    public class StudentRawResult
    {
        public int StudentId { get; set; }
        public string? StudentCodePrefix { get; set; }
        public string? StudentCodeNumber { get; set; }
        public string? AdmissionPrefix { get; set; }
        public string? AdmissionNumber { get; set; }
        public int? RollNo { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string? MiddelName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public int? ClassId { get; set; }
        public int? DivisionId { get; set; }
        public string? ClassName { get; set; }
        public string? DivisionName { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? FatherPhone { get; set; }
        public string? FatherEmail { get; set; }
        public string? FirstParentPhone { get; set; }
        public string? FirstParentEmail { get; set; }
    }
}
