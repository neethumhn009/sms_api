using Microsoft.CodeAnalysis.CSharp.Syntax;
using SMSystem.Entity.ModelDTO.examcategory;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class ExamcategoryMapper
    {
        public static GetcategoryDto ToGetcategory(this ExamCategory category)
        {
            return new GetcategoryDto
            {
                Id = category.Id,
                Examcategory = category.Examcategory,
                SchoolId = category.SchoolId,

            };
        }

        public static ExamCategory Tocreatecategory(this examcategoryDTO category)
        {
            return new ExamCategory
            {
                Examcategory = category.Examcategory,
                SchoolId = category.SchoolId,


            };
        }
    }
}
