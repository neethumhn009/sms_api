using SMSystem.Entity.ModelDTO.OtherReferenceDTO;
using SMSystem.Entity.ModelDTO.TextbookDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public static class OtherReferenceMapper
    {
        public static GetOtherReferenceDTO ToGetOtherReference(this OtherReference reference)
        {
            return new GetOtherReferenceDTO
            {
                ReferenceId = reference.ReferenceId,
                ReferenceTitle = reference.ReferenceTitle,
                Author = reference.Author,
                ClassId = reference.ClassId,
                ClassName = reference.Class?.Name ?? string.Empty,
                DivisionId = reference.DivisionId,
                DivisionName = reference.Division?.Name ?? string.Empty,
                SubjectId = reference.SubjectId,
                SubjectName = reference.Subject?.Name ?? string.Empty,
                SubjectTypeName = reference.Subject?.SubjectType.ToString() ?? string.Empty,
                SchoolId = reference.SchoolId,
                FileType = reference.FileType,
                Thumbnail = reference.Thumbnail,
                File = reference.File,
                Link = reference.Link



            };
        }

        public static OtherReference ToCreateOtherReference(this CreateOtherReferenceDTO referenceDto)
        {
            return new OtherReference
            {
                ReferenceTitle = referenceDto.ReferenceTitle,
                Author = referenceDto.Author,
                ClassId = referenceDto.ClassId,
                DivisionId = referenceDto.DivisionId,
                SubjectId = referenceDto.SubjectId,
                SchoolId = referenceDto.SchoolId,
                FileType = referenceDto.FileType,
                Link = referenceDto.Link,



            };

        }
    }
}
