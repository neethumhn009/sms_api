using System;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.StudentAttendanceDTO
{
    public class StudentAttendanceQuery
    {
        [Required]
        public required int ClassId { get; set; }
        [Required]
        public required int DivisionId { get; set; }
        [Required]
        public required DateTime Date { get; set; }

    }
}