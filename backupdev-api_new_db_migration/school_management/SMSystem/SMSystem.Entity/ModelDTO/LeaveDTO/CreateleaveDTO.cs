using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.LeaveDTO
{
    public class CreateleaveDTO
    {   
        public int schoolId {  get; set; }   
        public int academicyearId { get; set; }
        [RegularExpression(@"^[A-Za-z\s'-]{2,50}$", ErrorMessage = "LeaveCategory must be 2-50 characters long and contain only letters and spaces.")]

        public string? LeaveCategory { get; set; }
        [Required(ErrorMessage = "StartDate Required")]
        public DateOnly StartDate { get; set; }
        [Required(ErrorMessage = "EndDate Required")]
        public DateOnly EndDate { get; set; }
        public string? Other { get; set; }

        public IFormFile? Documents { get; set; }
        public int studentId { get; set; }
        public Leavetype Leavetype { get; set; }
        
    }
}
