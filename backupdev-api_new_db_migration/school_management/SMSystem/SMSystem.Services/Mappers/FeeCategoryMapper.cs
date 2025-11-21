using SMSystem.Entity.ModelDTO.FeeCategoryDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class FeeCategoryMapper
    {
        public static FeeCategory ToEntity(CreateFeeCategoryRequest request) =>
            new FeeCategory
            {
                CategoryName = request.CategoryName,
                CategoryType = request.FeeCategoryType,
                Description = request.Description,
                SchoolId = request.SchoolId,
                IsActive = request.IsActive,
                Optional = request.Optional, 
                
            };

        public static FeeCategory ToEntity(UpdateFeeCategoryRequest request) =>
    new FeeCategory
    {
        Id = request.Id,
        CategoryName = request.CategoryName,
        CategoryType = request.FeeCategoryType,
        Description = request.Description,
        SchoolId = request.SchoolId,
        IsActive = request.IsActive,
        Optional = request.Optional,
       
    };


        public static FeeCategoryDto ToDto(FeeCategory entity) =>
    new FeeCategoryDto
    {
        Id = entity.Id,
        CategoryName = entity.CategoryName,
        Type = entity.CategoryType,
        CategoryType = entity.CategoryType.ToString(),
        SchoolId = entity.SchoolId,
        School = entity.School?.SchoolName,
        Description = entity.Description,
        IsActive = entity.IsActive,
        Optional = entity.Optional,
    };

        public static CreateFeeCategoryResponse ToCreateResponse(FeeCategory entity) =>
            new CreateFeeCategoryResponse
            {
                Id = entity.Id,
                CategoryName = entity.CategoryName,
                Type = entity.CategoryType,
                CategoryType = entity.CategoryType.ToString(),
                Description = entity.Description,
                SchoolId = entity.SchoolId,
                IsActive = entity.IsActive,
                Optional = entity.Optional,
            };

        public static List<FeeCategoryDto> ToDtoList(IEnumerable<FeeCategory> entities) =>
            entities.Select(ToDto).ToList();
    }
}
