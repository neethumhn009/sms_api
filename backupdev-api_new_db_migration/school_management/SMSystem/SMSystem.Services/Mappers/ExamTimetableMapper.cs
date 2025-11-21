using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Models;


namespace SMSystem.Services.Mappers
{
    public static class ExamTimetableMapper
    {
        
        public static ExamTimeTable ToExamEntity(CreateExam dto)
        {
            return new ExamTimeTable
            {
                ExamName = dto.ExamName,
                schoolId = dto.SchoolId,
                
                academicyearid = dto.AcademicYearId,
                classid = dto.ClassId,
                fromdate = dto.FromDate,
                todate = dto.ToDate,
                ExamPublished = false,
                // Subjects will be added after saving ExamTimeTable
            };
        }

        public static Examsubjects ToExamSubjectEntity(CreateExamSubjectDTO dto, int examId)
        {
            return new Examsubjects
            {
                ExamDate = dto.ExamDate,
                ExamStartTime = dto.ExamStartTime,
                Duration = dto.Duration,
                ExamTotalMarks = dto.ExamTotalMarks,
                ExamMinimumMarks = dto.ExamMinimumMarks,
                SubjectId = dto.SubjectId,
                examId = examId
            };
        }
    
       public static GetExamDTO ToExamResponseDTO(ExamTimeTable exam, List<Examsubjects> subjects)
        {
            return new GetExamDTO
            {
                ExamId = exam.ExamID,
                ExamName = exam.ExamName,
                SchoolId = exam.schoolId,
                CreatedById = exam.createdbyid,
                AcademicYearId = exam.academicyearid,
                ClassId = exam.classid,
                FromDate = exam.fromdate,
                ToDate = exam.todate,
                ExamPublished = exam.ExamPublished,
                ExamSubjects = subjects.Select(s => new ClassInfoDTO
                {  ExamsubjectId=s.Id,
                    ExamDate = s.ExamDate,
                    ExamStartTime = s.ExamStartTime,
                    Duration = s.Duration,
                    ExamTotalMarks = s.ExamTotalMarks,
                    ExamMinimumMarks = s.ExamMinimumMarks,
                    SubjectId = s.SubjectId,
                    SubjectName = s.subjects?.Name,
                    SubjectType = s.subjects?.SubjectType.ToString() 
                }).ToList()
            };
        }
    }

}





