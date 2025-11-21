using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Income
    {
        public int IncomeId { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "First name cannot be longer than 50 characters.")]

        public FeeType FeeType { get; set; } = null!;

        public Division Division { get; set; } = null!;

        public Class Class { get; set; } = null!;

        public Student Student { get; set; } = null!;

        public int FeeTypeId { get; set; }

        public int ClassId { get; set; }

        public int DivisionId { get; set; }

        public int StudentId { get; set; }
        public string Status { get; set; }
        public string Comment { get; set; }

        public DateTime Date { get; set; }
        public int AcademicYearId { get; set; }
        public AcademicYear AcademicYear { get; set; }



    }
}
