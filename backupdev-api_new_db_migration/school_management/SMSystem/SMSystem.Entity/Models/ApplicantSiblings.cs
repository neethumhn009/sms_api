using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class ApplicantSiblings:BaseTimeEntry
    {
        public int ApplicantSiblingsId { get; set; }
        [ForeignKey("Student")]
        public int? StudentId { get; set; }
        public Student? Student { get; set; }

        [ForeignKey("Applicants")]
        public int? ApplicantId { get; set; }
        public Applicants? Applicants { get; set; }

    }
}
