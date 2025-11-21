
//using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;
//using SMSystem.Entity.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace SMSystem.Services.Mappers
//{
//    public static class ExamSubjectMapper
//    {
//        public static ExamSubjectResponseDTO ToExamSubjectResponseDTO(ExamTimeTable exam, List<Examsubjects> addedSubjects)
//        {
//            return new ExamSubjectResponseDTO
//            {
//                ExamId = exam.ExamID,
//                Classes = addedSubjects
//                    .GroupBy(subject => subject.classId)
//                    .Select(group =>
//                    {
//                        var examSchedule = group.FirstOrDefault()?.ExamClassSchedule; // Get ExamClassSchedule

//                        return new ClassWithSubjectsDTO
//                        {
//                            ClassId = group.Key,
//                            ExamScheduleId = examSchedule?.ExamClassScheduleId ?? 0, // Fetch ExamScheduleId
//                            IsPublished = examSchedule?.IsPublished ?? false, // Fetch Publish Status
//                            Subjects = group.Select(subject => new SubjectDetailsDTO
//                            {
//                                SubjectId = subject.SubjectId,
//                                ExamDate = subject.ExamDate,
//                                ExamStartTime = subject.ExamStartTime,
//                                TotalDuration = subject.Duration,
//                                ExamTotalMarks = subject.ExamTotalMarks,
//                            }).ToList()
//                        };
//                    }).ToList()
//            };
//        }
//    }
//}
