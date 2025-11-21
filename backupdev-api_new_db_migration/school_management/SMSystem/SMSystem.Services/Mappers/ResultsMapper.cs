using Microsoft.AspNetCore.Http;
using SMSystem.Entity.ModelDTO.ResultsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Mappers
{
    public static class ResultsMapper
    {
        public static GetresultsDTO ToGetresultsDTO(this Result resultsdto)
        {
            return new GetresultsDTO
            {   schoolId=resultsdto.SchoolId,
                classId = resultsdto.classId,
                TeacherId = resultsdto.TeacherId,
                divisionId = resultsdto.divisionId,
                academicyearId = resultsdto.academicYearId,
                SubjectName = resultsdto.subjects.Name,
                examId = resultsdto.examtypeId,
                ResultId = resultsdto.ResultId,
                //publishExam=resultsdto.publishExam,
                StudentResults = resultsdto.studentsresults.Select(sr => new GetStudentResultDTO
                {
                    studentId = sr.studentid,
                    WrittenMarks = sr.WrittenMarks,
                    PracticalMarks = sr.PracticalMarks,
                    InternalMarks = sr.InternalMarks,
                    VivaMarks=sr.VivaMarks,
                    Grade = sr.Grade
                    //Teachercomment=sr.Teachercomment,
                }).ToList()
            };
    }
        public static Result ToCreateresultsDTO(this CreateresultsDTO dto) {
            return new Result
            {   SchoolId=dto.schoolId,
                classId = dto.classId,
                divisionId = dto.divisionId,
                TeacherId=dto.TeacherId,
                academicYearId = dto.academicyearId,
                examtypeId = dto.examId,
                studentsresults = dto.StudentResults.Select(sr => new Studentresults
                {
                    studentid = sr.studentId,
                    WrittenMarks = sr.WrittenMarks,
                    PracticalMarks = sr.PracticalMarks,
                    InternalMarks = sr.InternalMarks,
                    VivaMarks=sr.VivaMarks,
                    //gradeid = sr.GradeId,
                    //Teachercomment=sr.Teachercomment

                }).ToList()
            };
        }
    }
}
