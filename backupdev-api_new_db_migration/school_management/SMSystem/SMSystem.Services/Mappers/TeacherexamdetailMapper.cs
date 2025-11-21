//using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;
//using SMSystem.Entity.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace SMSystem.Services.Mappers
//{
//    public static class TeacherexamdetailMapper
//    {
//        public static Teacherexamdetaildto ToteacherExamDetailDto(ExamTimeTable exams)
//        {
//            //var divisionNames = exams.examdivisions.Select(ed => ed.divisions?.Name).Distinct().ToList();
//            return new Teacherexamdetaildto
//            {
//                ExamID = exams.ExamID,
//                ExamName = exams.ExamName,
//                //ClassName = exams.Class.Name,
//                //DivisionNames = divisionNames,
//                Subjects = exams.examsubjects.Select(s => new teacherSubjectsExamDto
//                {
//                    SubjectName = s.subjects.Name,
//                    ExamDate = s.ExamDate,
//                    ExamStartTime = s.ExamStartTime,
                    
//                    TotalDuration = s.Duration,
                   
//                    ExamMinimumMarks = s.ExamMinimumMarks,
//                    ExamTotalMarks = s.ExamTotalMarks,
//                    portions = s.portions,
//                }).ToList()
//            };
//        }
//    }
//}
