using SMSystem.Entity.ModelDTO.ResultsDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class StudentDetailMapper
    {
       
     public static StudentDetailsDTO ToStudentDetailsDTO(Student student)
        {
            var fullName = $"{student.FirstName} {(string.IsNullOrEmpty(student.MiddelName) ? "" : student.MiddelName + " ")}{student.LastName}".Trim();
            return new StudentDetailsDTO
            {
                StudentId = student.StudentId,
                StudentName = fullName,
                RollNo = student.RollNo
            };
        }

        public static ClassDivisionWithStudentsDTO ToClassDivisionWithStudentsDTO(List<Student> students)
        {
            if (students == null || !students.Any())
                return null;

            var firstStudent = students.First();


            return new ClassDivisionWithStudentsDTO
            {
                ClassId = firstStudent.ClassId,
                ClassName = firstStudent.Class.Name, // Assuming Class entity has a Name property
                DivisionId = firstStudent.DivisionId,
                DivisionName = firstStudent.Division.Name, // Assuming Division entity has a Name property
                Students = students.Select(ToStudentDetailsDTO).ToList()
            };
        }
    }
}

