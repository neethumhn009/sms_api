using SMSystem.Entity.ModelDTO.categoryDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class categoryMapper
    {
        public static GetcategoryDTO getcategory(this LeaveCategory catDTO)
        {
            return new GetcategoryDTO
            {   
                categoryId = catDTO.categoryId,
               name= catDTO.name,

            };
        }
        public static LeaveCategory createcategory(this CreatecategoryDTO categoryDTO)
        {
            return new LeaveCategory
            {
                name = categoryDTO.name,
            };
        }
            
    }
}
