using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.Homwork
{
    public class CreateHomeworkDTO
    {
        public int? schoolId { get; set; }
        public int? academicyearId { get; set; }
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public int SubjectId { get; set; }
        public string? DescriptionText { get; set; } = null!;
        public IFormFile? DescriptionFile { get; set; } = null!;
        [Required(ErrorMessage = "Due Date is required.")]
        [DataType(DataType.Date)]
        public DateOnly DueDate { get; set; }
        public string? TeacherId { get; set; }
    }
}
