using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SMSystem.Entity.ModelDTO.currentmedicationDTO
{
    public class createmedicationDTO
    {
        [Required(ErrorMessage = "School Id is required.")]
        public int SchoolId { get; set; }

        [Required(ErrorMessage = "MedicationName is required.")]
        public string MedicationName { get; set; }
        public string? MedicationDosage { get; set; }
        public string? MedicationFrequency { get; set; }
        [Required(ErrorMessage = "startdate  required.")]
        public DateOnly MedicationStartDate { get; set; }
        public DateOnly MedicationEndDate { get; set; }
        public string? Description { get; set; }
        public IFormFile? MedicationNotes { get; set; }


    }
}
