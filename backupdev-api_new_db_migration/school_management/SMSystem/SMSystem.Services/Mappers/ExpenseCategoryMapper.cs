using SMSystem.Entity.ModelDTO.ExpenseCategoryDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class ExpenseCategoryMapper
    {
        public static ExpenseCategory ToEntity(CreateExpenseCategoryRequest request)
        {
            return new ExpenseCategory
            {
                CategoryName = request.CategoryName,
                Description = request.Description,
                SchoolId = request.SchoolId,
                AcademicYearId = request.AcademicYearId,
                IsActive = request.IsActive
            };
        }

        public static ExpenseCategory ToEntity(UpdateExpenseCategoryRequest request)
        {
            return new ExpenseCategory
            {
                Id = request.Id,
                CategoryName = request.CategoryName,
                Description = request.Description,
                AcademicYearId= request.AcademicYearId,
                SchoolId = request.SchoolId,
                IsActive = request.IsActive
            };
        }

        public static CreateExpenseCategoryResponse ToCreateResponse(ExpenseCategory entity)
        {
            return new CreateExpenseCategoryResponse
            {
                Id = entity.Id,
                CategoryName = entity.CategoryName,
                Description = entity.Description,
                IsActive = entity.IsActive
            };
        }

        public static ExpenseCategoryDto ToDto(ExpenseCategory entity)
        {
            return new ExpenseCategoryDto
            {
                Id = entity.Id,
                CategoryName = entity.CategoryName,
                Description = entity.Description,
                AcademicYearId = entity.AcademicYearId,
                AcademicYear = entity.AcademicYear.Description,
                IsActive = entity.IsActive
            };
        }

        public static List<ExpenseCategoryDto> ToDtoList(IEnumerable<ExpenseCategory> entities)
        {
            return entities.Select(ToDto).ToList();
        }
    }
}
