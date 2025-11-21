using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.ClasstimetableDTO
{
    public class CreatetimetableDTO
    {
        [Required(ErrorMessage = "Day is required.")]
        public string Day { get; set; }

      

        public int classId { get; set; }
        

        public int divisionId { get; set; }
        


        public int subId { get; set; }
        

        public string teacherId { get; set; }
       

        [Required(ErrorMessage = "Time is required.")]

        public string TimeFrom { get; set; }
        [Required(ErrorMessage = "Time is required.")]
        public string TimeTo { get; set; }
        public int schoolId { get; set; }
        public int academicyearId { get; set; }
        

        
    }
}

