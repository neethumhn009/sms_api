using SMSystem.Entity.ModelDTO.examcategory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Mappers
{
    public static class ExamtypeCategoryMapper
    {
       
        
            public static GetexamcategoryDto ToGetCategory(this ExamCategory category)
            {
                return new GetexamcategoryDto
                {
                    Id = category.Id,
                    Examcategory = category.Examcategory
                };
            }

            public static GetExamCategoryGroupedDTO ToGetGroupedCategory(this List<ExamCategory> categories, int schoolId)
            {
                return new GetExamCategoryGroupedDTO
                {
                    SchoolId = schoolId,
                   
                    Categories = categories.Select(c => c.ToGetCategory()).ToList()
                };
            }
        }

    }
