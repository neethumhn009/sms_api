using SMSystem.Entity.ModelDTO.GradebookDTO;
using SMSystem.Entity.ModelDTO.promotiondto;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class classpromoteMapper
    {
        public static getpromotestudentsdto ToStudentResultDTO(this Student student)
        {
            return new getpromotestudentsdto
            {
                StudentId = student.StudentId,
                FullName = $"{student.FirstName} {student.MiddelName ?? ""} {student.LastName}".Trim(),
                //Result = student.studentsresults?.FirstOrDefault()?.GradeMark?.GradeName, // Assuming GradeMark has GradeName
                //PromotedTo = student.Class?.Name
            };
            }
        public static StudentPromotionDetailDTO ToStudentPromotionDetailDTO(this Student student)
        {
            return new StudentPromotionDetailDTO
            {
                StudentId = student.StudentId,
                FullName = $"{student.FirstName} {student.MiddelName ?? string.Empty} {student.LastName}".Trim(),
                CurrentClass = student.Class?.Name ?? "N/A",
                CurrentDivision = student.Division?.Name ?? "N/A"
            };
        }
        public static GetClasspromotion ToPromotionResponseDTO(Promotion promotion, Student student)
        {
            return new GetClasspromotion
            {
                StudentId = promotion.studentId,
                FromAcademicYearId = promotion.fromAcademicyear,
                FromClassId = promotion.fromClassId,
                FromDivisionId = promotion.fromDivisionId,
                ToAcademicYearId = promotion.ToAcademicyear,
                ToClassId = promotion.ToClassId,
                ToDivisionId = promotion.ToDivisionId,
                StudentTableUpdateddata = new UpdatedStudentDTO
                {   StudentId=student.StudentId,
                    StudentName = student?.FirstName ?? "N/A",
                    AcademicYearId = student?.AcademicYearId ?? 0,
                    ClassId = student?.ClassId ?? 0,
                    DivisionId = student?.DivisionId ?? 0
                }


            };
        }
     }
}
