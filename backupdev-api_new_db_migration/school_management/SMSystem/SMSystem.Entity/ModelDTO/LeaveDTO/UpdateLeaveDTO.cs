using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.LeaveDTO
{
    public class UpdateLeaveDTO
    {
        [Required]
        public int AcademicYearId { get; set; }
        [Required]
        public Leavetype LeaveType { get; set; }
        [Required]
        public string LeaveCategory { get; set; }
        public string? Other { get; set; }
        [Required]
        public DateOnly StartDate { get; set; }
        [Required]
        public DateOnly EndDate { get; set; }
        public IFormFile? Documents { get; set; }
    }
}
