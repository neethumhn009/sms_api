//using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;
//using SMSystem.Entity.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace SMSystem.Services.Mappers
//{
//    public static class TeacherexamMapper
//    {
//        public static Getteacherexamdto ToGetteacherexamdto(this ExamTimeTable exam)
//        {


//            return new Getteacherexamdto
//            {
//                createdbyid = exam.createdbyid,
//                ExamID = exam.ExamID,
//                ExamName = exam.ExamName,



//                schoolId = exam.schoolId,
//                Divisions = exam.examdivisions?
//    .Select(ed => new teacherDivisionInfoDTO
//    {
//        examdivisionId = ed.examdivisionId, // Assuming 'Id' is correct for 'examdivision'
//        DivisionId = ed.DivisionId ?? 0, // Handles nullable int
//        DivisionName = ed.divisions?.Name ?? "Unknown Division" // Accessing a property of Division
//    }).ToList() ?? new List<teacherDivisionInfoDTO>(),

//                Class = exam.ExamClasses?
//    .Select(ec => new teacherClassInfoDTO
//    {
//        examclassId = ec.ExamClassId, // Ensure 'Id' exists in 'examclass'
//        ClassId = ec.ClassId,
//        className = ec.Class?.Name ?? "Unknown Class" // Accessing a property of Class
//    }).ToList() ?? new List<teacherClassInfoDTO>(),


//                Subjects = exam.examsubjects?
//                    .Select(es => new teacherSubjectExamDetailsDTO
//                    {
//                        academicyearId = es.academicyearId,
//                        academicyearName =
//                    $"{es.academicyear.StartDate.Year}-{es.academicyear.EndDate.Year}",
//                        Id = es.Id,
//                        SubjectId = es.SubjectId,
//                        SubjectName = es.subjects?.Name ?? "Unknown Subject",
//                        ExamDate = es.ExamDate,
//                        ExamStartTime = es.ExamStartTime,

//                        TotalDuration = es.Duration,
//                        portions = es.portions,

//                        ExamTotalMarks = es.ExamTotalMarks,
//                        ExamMinimumMarks = es.ExamMinimumMarks
//                    }).ToList() ?? new List<teacherSubjectExamDetailsDTO>()
//            };
//        }
//        public static List<Getteacherexamdto> ToGetteacherexamdtolist(this List<ExamTimeTable> exams)
//        {
//            return exams.Select(exam => exam.ToGetteacherexamdto()).ToList();
//        }
//        public static ExamTimeTable ToteacherExamTimeTable(this teachercreateexamdto createExamDto)
//        {
//            return new ExamTimeTable
//            {
//                createdbyid = createExamDto.createdbyid,
//                ExamName = createExamDto.ExamName,



//                schoolId = createExamDto.schoolId,
//                ExamClasses = createExamDto.classId
//                    .Select(classId => new examclass
//                    {
//                        ClassId = classId
//                        // Assuming `divisions` is not required here for creation
//                    }).ToList(),

//                examdivisions = createExamDto.DivisionId
//                    .Select(divisionId => new Examdivision
//                    {
//                        DivisionId = divisionId
//                        // Assuming `divisions` is not required here for creation
//                    }).ToList(),

//                examsubjects = createExamDto.Subjects
//                    .Select(subject => new Examsubjects
//                    {
//                        SubjectId = subject.SubjectId,
//                        ExamDate = subject.ExamDate,
//                        ExamStartTime = subject.ExamStartTime,

//                        Duration = subject.TotalDuration,

//                        ExamTotalMarks = subject.ExamTotalMarks,
//                        ExamMinimumMarks = subject.ExamMinimumMarks,
//                    }).ToList()
//            };



//        }
//    }
//}
