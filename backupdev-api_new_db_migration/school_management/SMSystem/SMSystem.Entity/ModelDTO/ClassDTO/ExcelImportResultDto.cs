using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ClassDTO
{
    public class ExcelImportResultDto
    {
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public List<string> Errors { get; set; } = new();
    }
    public class ExcelClassDivisionRowDto
    {
        public string ClassName { get; set; }
        public string DivisionName { get; set; }
        public int Capacity { get; set; }
        public string? Location { get; set; }
        public string? RoomNumber { get; set; }
        public string? TeacherName { get; set; }
    }
}
