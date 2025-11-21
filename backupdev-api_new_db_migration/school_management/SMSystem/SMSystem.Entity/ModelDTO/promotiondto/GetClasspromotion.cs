using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.promotiondto
{
    public class GetClasspromotion
    {
        public int? StudentId { get; set; }
        public int? FromAcademicYearId { get; set; }
        public int? FromClassId { get; set; }
        public int? FromDivisionId { get; set; }
        public int? ToAcademicYearId { get; set; }
        public int? ToClassId { get; set; }
        public int? ToDivisionId { get; set; }
                    
        public UpdatedStudentDTO StudentTableUpdateddata { get; set; }
    }
    public class UpdatedStudentDTO
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } // Assuming FullName exists in Student entity
        //public int RollNumber { get; set; }     // Assuming RollNo exists in Student entity
        public int? AcademicYearId { get; set; }
        public int ?ClassId { get; set; }
        public int? DivisionId { get; set; }
    }
}
