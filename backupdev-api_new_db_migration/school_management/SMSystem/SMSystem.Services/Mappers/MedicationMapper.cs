using SMSystem.Entity.ModelDTO.currentmedicationDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Mappers;

namespace SMSystem.Services.Mappers
{
    public static class MedicationMapper
    {
        public static GetmedicationDTO ToGetmedicationDTO(this StudentCurrentMedication medication)
        {
            return new GetmedicationDTO
            {
              CurrentMedicationId = medication.CurrentMedicationId,
              
              StudentId= medication.StudentId,
              StudentName= medication.students != null
                          ? $"{medication.students.FirstName} {(string.IsNullOrWhiteSpace(medication.students.MiddelName) ? "" : medication.students.MiddelName + " ")}{medication.students.LastName}"
                          : null,
              MedicationName = medication.MedicationName,
              MedicationDosage = medication.MedicationDosage,
              MedicationFrequency = medication.MedicationFrequency,
              MedicationStartDate = medication.MedicationStartDate,
              MedicationEndDate = medication.MedicationEndDate,
              Description = medication.Description,
              MedicationNotesName = medication.MedicationNotesName,
              SchoolId = medication.SchoolId,

            };
        }
        public static StudentCurrentMedication ToCreateMedicationsDTO(this createmedicationDTO medicationCreate)
        {
            return new StudentCurrentMedication
            {
                MedicationName = medicationCreate.MedicationName,
                MedicationDosage = medicationCreate.MedicationDosage,
                MedicationNotes = medicationCreate.MedicationNotes,
                MedicationStartDate = medicationCreate.MedicationStartDate,
                MedicationEndDate = medicationCreate.MedicationEndDate,
                Description= medicationCreate.Description,
                MedicationFrequency = medicationCreate.MedicationFrequency,
                SchoolId= medicationCreate.SchoolId,
                
            };
        }
        public static StudentCurrentMedication ToUpdateMedicationsDTO(this UpdatemedicationDTO medicationUpdate)
        {
            return new StudentCurrentMedication
            {
                MedicationName = medicationUpdate.MedicationName,
                MedicationDosage = medicationUpdate.MedicationDosage,
                MedicationNotes = medicationUpdate.MedicationNotes,
                MedicationStartDate = medicationUpdate.MedicationStartDate,
                MedicationEndDate = medicationUpdate.MedicationEndDate,
                Description = medicationUpdate.Description,
                MedicationFrequency = medicationUpdate.MedicationFrequency,
                SchoolId = medicationUpdate.SchoolId,

            };
        }

    }
}
