using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class StudentCurrentMedication
    {
        [Key]
        public int CurrentMedicationId { get; set; }
        public int StudentId { get; set; }
        [ForeignKey("School")]
        public int SchoolId { get; set; }
        public string MedicationName { get; set; }
        public string? MedicationDosage { get; set; }
        public string? MedicationFrequency { get; set; }
        public DateOnly MedicationStartDate { get; set; }
        public DateOnly MedicationEndDate { get; set; }
        public string? Description { get; set; }
        public string? MedicationNotesName { get; set; }

        [NotMapped]
        public IFormFile? MedicationNotes { get; set; }

        //Navigation property
        public Student students { get; set; } = null!;
        public virtual School? School { get; set; } = null;


    }
}
