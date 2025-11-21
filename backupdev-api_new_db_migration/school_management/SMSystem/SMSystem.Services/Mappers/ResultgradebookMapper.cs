using SMSystem.Entity.ModelDTO.ResultsDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class ResultgradebookMapper
    {
        public static Resultgradebookdto ToResultgradebookdto(this Gradebook gradebook, string SchoolName, string className, string section, string examName, List<GradebookEntryDTO> entries, string StudentName, int? RollNo)
        {
            return new Resultgradebookdto
            {

                SchoolName = SchoolName,
                ClassName = className,
                Section = section,
                ExamName = examName,
                PrintingDate = gradebook.PrintingDate,
                ResultDate = gradebook.ResultDate,
                BackgroundImage = gradebook.BackgroundImage,
                certificateName = gradebook.CertificateName,
                Entries = entries,
                StudentName = StudentName,
                RollNo = RollNo,
               

            };

        }

        public static GradebookEntryDTO ToGradebookEntryDTO(this Studentresults studentResult, IEnumerable<Examsubjects> examSubjects, IEnumerable<GradeMark> gradeMarks)
        {
            // Parse marks
            int numericMarks = ParseMarks(studentResult.Marks);

            // Determine grade
            var grade = GetGrades(numericMarks, gradeMarks);

            // Determine result status
            // Fetch the minimum passing marks for the subject from ExamSubjects
            var examSubject = examSubjects.FirstOrDefault(es => es.SubjectId == studentResult.results.subjects.SubjectId);
            var minimumMarks = examSubject?.ExamMinimumMarks ?? 0;  // Default to 0 if not found

            // Determine result status based on minimum marks
            string resultStatus = numericMarks >= minimumMarks ? "Pass" : "Fail";

            return new GradebookEntryDTO
            {
                Subject = studentResult.results.subjects.Name,
                Marks = studentResult.Marks,
                Grade = grade,
                ResultStatus = resultStatus,
                Teachercomment = studentResult.Teachercomment
            };
        }
        // Parse marks
        private static int ParseMarks(string marks)
        {
            return int.TryParse(marks, out var result) ? result : 0;  // Treat "A" or invalid entries as 0
        }

        // Determine grade based on marks
        private static string GetGrades(int marks, IEnumerable<GradeMark> gradeMarks)
        {
            var grade = gradeMarks.FirstOrDefault(gm => gm.PercentageFrom <= marks && gm.PercentageUpto >= marks);
            return grade?.GradeName ?? "No Grade";  // If grade not found, return "No Grade"
        }


    }

}


