using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.AssignTeacherDTO
{
    public class CreateAssignDTO
    {
       [Required(ErrorMessage = "SchoolId is required")]
        public int schoolId { get; set; }
        [Required(ErrorMessage ="teacherId is required")]
        public string teacher_id { get; set; }
        [Required(ErrorMessage = "Classes are required")]
        public List<ClassWithDivisionsDTO> Classes { get; set; }

    }
    public class ClassWithDivisionsDTO
    {
        public int ClassId { get; set; }
        public List<int> DivisionIds { get; set; }
    }
    public class UpdateAssignDTO
    {
        [Required(ErrorMessage = "AssignTeacherId is required")]
        public int assign_teacherId { get; set; }

        [Required(ErrorMessage = "SchoolId is required")]
        public int schoolId { get; set; }

        [Required(ErrorMessage = "TeacherId is required")]
        public string teacher_id { get; set; }

        [Required(ErrorMessage = "Classes are required")]
        public List<ClassWithDivisionsDTO> Classes { get; set; }
    }
}
