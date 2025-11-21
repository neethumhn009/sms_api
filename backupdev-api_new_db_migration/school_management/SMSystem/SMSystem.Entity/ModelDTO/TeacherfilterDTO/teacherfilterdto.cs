using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.TeacherfilterDTO
{
    public class teacherfilterdto
    {
        [Required(ErrorMessage ="SchoolId is required")]
        public int SchoolId { get; set; }
        public string? Name { get; set; }
        public DateOnly? DateOfJoin { get; set; }
        public string? SubjectName { get; set; }   
        public string? ClassName { get; set; }     
        public string? DivisionName { get; set; }
        [Required(ErrorMessage = "PageNumber is required")]
        public int PageNumber { get; set; }
        [Required(ErrorMessage = "PageSize is required")]
        public int PageSize { get; set; } 
    }

}

