using SMSystem.Entity.ModelDTO.GradebookDTO;
using SMSystem.Entity.ModelDTO.TextbookDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class GradebookMapper
    {
        public static GetGradebookDTO ToGetGradebook(this Gradebook gradebook)
        {
            return new GetGradebookDTO
            {
                GradebookId = gradebook.GradebookId,
                CertificateName = gradebook.CertificateName,
                ExamName = gradebook.ExamTimeTable?.ExamName ?? string.Empty,
                ExamCenter = gradebook.ExamCenter,
                ExamId = gradebook.ExamId,
                SchoolId = gradebook.SchoolId,
                BodyText = gradebook.BodyText,
                FooterText = gradebook.FooterText,
                PrintingDate = gradebook.PrintingDate,
                ResultDate = gradebook.ResultDate,
                BackgroundImage = gradebook.BackgroundImage,
                publishGradebook = gradebook.publishGradebook,



            };
        }

        public static Gradebook ToCreateGradebook(this CreateGradebookDTO GradebookDto)
        {
            return new Gradebook
            {
                CertificateName = GradebookDto.CertificateName,
                ExamCenter = GradebookDto.ExamCenter,
                ExamId = GradebookDto.ExamId,
                SchoolId= GradebookDto.SchoolId,
                BodyText = GradebookDto.BodyText,
                FooterText = GradebookDto.FooterText,
                PrintingDate = GradebookDto.PrintingDate,
                ResultDate = GradebookDto.ResultDate,


            };

        }
        public static StudentDetailsDTO ToStudentDetailDTO(this Student student, ExamTimeTable examTimeTable, Examsubjects examSubject)
        {
            return new StudentDetailsDTO
            {
                StudentId = student.StudentId,
                StudentName = $"{student.FirstName} {student.LastName}",
                RollNo = student.RollNo,
                ClassName = student.Class?.Name ?? "N/A",
                DivisionName = student.Division?.Name ?? "N/A",
                ExamId = examTimeTable.ExamID,
                ExamName = examTimeTable.ExamName,
                ExamDate = examSubject.ExamDate
            };
        }
    }
}
