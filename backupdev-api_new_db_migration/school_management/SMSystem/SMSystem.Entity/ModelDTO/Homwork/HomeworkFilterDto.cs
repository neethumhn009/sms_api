using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace SMSystem.Entity.ModelDTO.Homwork
{
   public class HomeworkFilterDto
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;

        public int DivisionId { get; set; }
        public string DivisionName { get; set; } = string.Empty;

        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = string.Empty;

        public string DescriptionText { get; set; } = string.Empty;
        public DateOnly DueDate { get; set; }
    }
    public class CreateNotificationDTO
    {
        public int HomeworkId { get; set; }
        [Required(ErrorMessage = "NotificationContent required")]
        public string NotificationContent { get; set; } = null!;
        public int StudentId { get; set; }
        public string TeacherId { get; set; } = null!;
        //public string? ParentId { get; set; }
    }

}
