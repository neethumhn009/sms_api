using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.examcategory
{
    public class GetExamCategoryGroupedDTO
    {
        public int SchoolId { get; set; }
       
        public List<GetexamcategoryDto> Categories { get; set; }
    }
    public class GetexamcategoryDto
    {
        public int Id { get; set; }
        public string Examcategory { get; set; }


    }
}
