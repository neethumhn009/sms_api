using SMSystem.Entity.ModelDTO.ResultsDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class StudentmarkMapper
    {
        public static List<StudentMarkDTO?> ToStudentMarkDTO(IEnumerable<Studentresults> studentResults, int subjectId, bool isSubmitted)
        {
            return studentResults
                .GroupBy(sr => sr.studentid)
                .Select(g =>
                {
                    var student = g.First().students;
                    var studentMark = g.FirstOrDefault(s => s.results.subjects.SubjectId == subjectId);

                    if (studentMark == null)
                        return null;

                    var writtenmarks = studentMark.WrittenMarks;
                    var practicalmarks = studentMark.PracticalMarks;
                    var internalmarks = studentMark.InternalMarks;
                    var vivamarks = studentMark.VivaMarks;
                    var IsGradebookGenerated = studentMark.IsGradebookGenerated;

                    string grade;
                    

                    
                    // Retrieve TeacherComment from studentMark
                    var teacherComment = studentMark.Teachercomment;
                    // Assuming subjects can be accessed from studentMark
                    var subjectName = studentMark.results.subjects.Name; // Access subject name


                    return new StudentMarkDTO
                    {
                        StudentId = g.Key,
                        AdmissionPrefix = student.AdmissionPrefix,
                        AdmissionNumber =student.AdmissionNumber,
                        StudentName = $"{student.FirstName} {(string.IsNullOrWhiteSpace(student.MiddelName) ? "" : student.MiddelName + " ")}{student.LastName}",
                        RollNo = student.RollNo,
                        WrittenMarks = writtenmarks,
                        PracticalMarks = practicalmarks,
                        InternalMarks = internalmarks,
                        VivaMarks = vivamarks,
                        TeacherComment=teacherComment,
                        SubjectName = subjectName,
                        IsSubmitted = isSubmitted,
                        IsGradebookGenerated = IsGradebookGenerated


                    };
                })
                .Where(dto => dto != null)
                .ToList();
        }

        private static string GetGrade(int marks, IEnumerable<GradeMark> gradeMarks)
        {
            var grade = gradeMarks.FirstOrDefault(g => g.PercentageFrom <= marks && g.PercentageUpto >= marks);
            return grade?.GradeName ?? "No Grade";
        }
    }
}

