using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;
using System;
using System.Collections.Generic;
using System.Linq;

using System.Threading.Tasks;
using SMSystem.Entity.Models;
using DocumentFormat.OpenXml.VariantTypes;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace SMSystem.Services.Mappers
{
    public static class ExamdetailMapper
    {
        //public static Examdetailsdto ToExamDetailDto(ExamTimeTable exams, int classId)
        //{
        //    //var academicYear = exams.examsubjects
        //    //    .Select(s => $"{s.academicyear.StartDate.Year}-{s.academicyear.EndDate.Year}")
        //    //    .FirstOrDefault();
        //    var classNames = exams.ExamTimeTable
        //        .Where(ec => ec.ClassId == classId) // Filter by the specific classId
        //        .Select(ec => ec.Class?.Name)
        //        .Distinct()
        //        .ToList();

        //    return new Examdetailsdto
        //    {
        //        ExamID = exams.ExamID,
        //        ExamName = exams.ExamName,
        //        ClassNames = classNames, // Now filtered by the given classId
        //                                 // Example format
        //        SchoolName = exams.school.SchoolName,
        //        SchoolId = exams.schoolId,
        //        AcademicYear = academicYear,
        //        Subjects = exams.examsubjects.Select(s => new SubjectsExamDto
        //        {

        //            SubjectName = s.subjects.Name,
        //            ExamDate = s.ExamDate,
        //            ExamStartTime = s.ExamStartTime,

        //            TotalDuration = s.Duration,

        //            ExamMinimumMarks = s.ExamMinimumMarks,
        //            ExamTotalMarks = s.ExamTotalMarks,
        //        }).ToList()
        //    };
        //}
        //public static ExamDetailByIdDto ToExamDetailByIdDto(ExamTimeTable exam)
        //{
        //    return new ExamDetailByIdDto
        //    {
        //        ExamId = exam.ExamID,
        //        ExamName = exam.ExamName,
        //        SchoolId = exam.schoolId,
        //        academicyearId = exam.examsubjects.FirstOrDefault()?.academicyear?.AcademicYearId ?? 0,
        //        AcademicYear = exam.examsubjects.FirstOrDefault()?.academicyear != null
        //    ? $"{exam.examsubjects.First().academicyear.StartDate.Year}-{exam.examsubjects.First().academicyear.EndDate.Year}"
        //    : null,
        //        Classes = exam.ExamClasses
        //         .GroupBy(ec => ec.ClassId)
        //         .Select(c => new ClassDetailsDTO
        //         {
        //             ClassId = c.Key,
        //             ClassName = c.First().Class.Name,
        //             ExamClassScheduleId = exam.examsubjects.FirstOrDefault(es => es.classId == c.Key)?.ExamClassScheduleId ?? 0,
        //             PublishExam = exam.examsubjects.FirstOrDefault(es => es.classId == c.Key)?.ExamClassSchedule?.IsPublished == true ? 1 : 0,
        //             Subjects = exam.examsubjects
        //                 .Where(es => es.classId == c.Key)
        //                 .Select(es => new examSubjectDetailsDTO
        //                 {   rowId =  es.Id,
        //                     SubjectId = es.SubjectId,
        //                     SubjectName = es.subjects.Name,
        //                     ExamDate = es.ExamDate,
        //                     ExamStartTime = es.ExamStartTime,
        //                     Duration = es.Duration,
        //                     ExamTotalMarks = es.ExamTotalMarks ?? 0,
                            
        //                 }).ToList()
        //         }).ToList()
        //    };
        //}
    }
}

