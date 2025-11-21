using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.currentmedicationDTO
{
    public class GetmedicationDTO
    {
        public int CurrentMedicationId { get; set; }
        public int StudentId { get; set; }
        public int SchoolId { get; set; }
        public string StudentName { get; set; }
        public string MedicationName { get; set; }
        public string? MedicationDosage { get; set; }
        public string? MedicationFrequency { get; set; }
        public DateOnly MedicationStartDate { get; set; }
        public DateOnly MedicationEndDate { get; set; }
        public string? Description { get; set; }
        public string? MedicationNotesName { get; set; }
    }
}
