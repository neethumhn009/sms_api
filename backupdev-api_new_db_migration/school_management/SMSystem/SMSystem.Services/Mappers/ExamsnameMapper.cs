//using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;
//using SMSystem.Entity.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;


//namespace SMSystem.Services.Mappers
//{
//    public static class ExamsnameMapper
//    {

//        public static ExamGroupedResponse ToExamGroupedResponse(List<ExamTimeTable> exams)
//        {
//            if (exams == null || !exams.Any())
//                throw new ArgumentException("The exams list cannot be null or empty.");

//            var firstExam = exams.First();

//            return new ExamGroupedResponse
//            {
//                SchoolId = firstExam.school.Id,
//                SchoolName = firstExam.school.SchoolName,
//                Exams = exams.Select(exam => new Examnamesdto
//                {
//                    ExamID = exam.ExamID,
//                    ExamName = exam.ExamName,
//                    Classes = exam.ExamClasses.Select(cls => new ClassDto
//                    {
//                        ClassId = cls.ClassId,
//                        ClassName = cls.Class.Name // Assuming `Class` has a `ClassName` property
//                    }).ToList()
//                }).ToList()
//            };
//        }

//    }
//}
