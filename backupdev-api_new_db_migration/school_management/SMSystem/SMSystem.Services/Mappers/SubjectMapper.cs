using SMSystem.Entity.ModelDTO.SubjectDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class SubjectMapper
    {
        public static GetSubjectDTO ToGetSubjectDTO(this Subject SubjectDTO)
        {

            return new GetSubjectDTO
            {
                SubjectId = SubjectDTO.SubjectId,
                SchoolId = SubjectDTO.SchoolId,
                Name = SubjectDTO.Name,
                subjectcode=SubjectDTO.Subjectcode,
                academicstageId=SubjectDTO.academicstageId,
                academicstagename = SubjectDTO.AcademicsStage?.levelName ?? string.Empty,
                departmentname = SubjectDTO.Department?.DepartmentName ?? string.Empty,

                departmentId = SubjectDTO.depId,

                //SubjectType = (int)SubjectDTO.SubjectType, // Cast enum to int if needed
                //PracticalNames = SubjectDTO.PracticalName ?? null
                SubjectTypeValue = SubjectDTO.SubjectType.HasValue
            ? (int)SubjectDTO.SubjectType.Value
            : (int?)null,

                CategorySubjectValue = SubjectDTO.categorysubject.HasValue
            ? (int)SubjectDTO.categorysubject.Value
            : (int?)null,

                SubjectTypeName = SubjectDTO.SubjectType.HasValue
            ? Enum.GetName(typeof(SubjectTypeEnum), SubjectDTO.SubjectType.Value) ?? "null"
            : "null",
                categorysubject = SubjectDTO.categorysubject.HasValue
            ? Enum.GetName(typeof(categorysubject), SubjectDTO.categorysubject.Value) ?? "null"
            : "null",

                streamIds = SubjectDTO.Subjectstreams?.Select(ss => ss.streamId).ToList() ?? new List<int>(),
                streamNames = SubjectDTO.Subjectstreams?
            .Select(ss => ss.StreamSchool?.streamName)
            .Where(n => !string.IsNullOrEmpty(n))
            .ToList() ?? new List<string>()
            };
        }

        public static Subject ToCreateSubjectDTO(this CreateSubjectDTO SubjectDTO)
        {

            return new Subject
            {
                Name = SubjectDTO.Name,
                SchoolId = SubjectDTO.SchoolId,
                SubjectType = SubjectDTO.SubjectType,
                categorysubject=SubjectDTO.categorysubject,
                academicstageId=SubjectDTO.academicstageId,
                depId=SubjectDTO.departmentId,
                Subjectcode=SubjectDTO.SubjectCode,

            };
        }


    }
}
