using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.LeaveRequest
{
    public class CreateLeaveRequestDto
    {
        public string ParentId { get; set; }
        public int StudentId { get; set; }
        public CategoryLeave? CategoryLeave { get; set; }
        public string TeacherId { get; set; }
        public int SchoolId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public IFormFile? SubmittedFile { get; set; }
        public string Reason { get; set; }
        public LeaveRequestStatus Status { get; set; } = LeaveRequestStatus.Applied;
        [Required (ErrorMessage="provide a valid academic year")]
        public int? academicyearId { get; set; }
    }

}
