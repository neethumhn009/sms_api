using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class TimetableConfig
    {
        public int Id { get; set; }
        public string DataValue { get; set; }
        /// <summary>
        /// Kept for backward compatibility. Can be used to store additional parameters if needed.
        /// </summary>
        public string? Parameter { get; set; }
        public int? SchoolId { get; set; }
        public School? School { get; set; }
        public int AcademicYearId { get; set; }
        public AcademicYear AcademicYear { get; set; }
        public int AcademicStageId { get; set; }
        public AcademicsStage AcademicsStage { get; set; }
    }
}