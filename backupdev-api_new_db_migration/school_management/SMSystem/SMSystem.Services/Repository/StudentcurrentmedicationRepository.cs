using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class StudentcurrentmedicationRepository:StudentCurrentMedicationInterface
    {
        private readonly ApplicationDbContext _context;
        public StudentcurrentmedicationRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<StudentCurrentMedication> CreatemedicationAsync(int studentId,StudentCurrentMedication medication)
    {
        var studentExists = await _context.Students.FirstOrDefaultAsync(c => c.StudentId == studentId);
        if (studentExists is null)
        {
            throw new Exception($"Class with ID {studentId} does not exist.");
        }
        medication.StudentId = studentId;
         await _context.medications.AddAsync(medication);
         await _context.SaveChangesAsync();
            return medication;

        }
        public async Task<List<StudentCurrentMedication>> GetMedicationsByStudentIdAsync(int studentId)
        {
            var medications = await _context.medications
                                             .Include(m => m.students) // Eagerly load the Student entity
                                             .Where(m => m.StudentId == studentId)
                                             .ToListAsync();

            if (!medications.Any())
            {
                throw new Exception($"No medications found for student");
            }

            return medications;
        }

        public async Task<List<StudentCurrentMedication>> GetAllMedicationsAsync(int schoolId)
        {
            var medications = await _context.medications
                                             .Include(m => m.students) // Eagerly load the Student entity
                                             .Where(m => m.SchoolId == schoolId)
                                             .ToListAsync();

            if (!medications.Any())
            {
                throw new Exception($"No medications found for Student");
            }

            return medications;
        }
        public async Task<StudentCurrentMedication?> GetmedicationByIdAsync(int id)
        {

            var med = await _context.medications.Include(c => c.students).FirstOrDefaultAsync(c => c.CurrentMedicationId == id);

            if (med == null) return null;

            return med;
        }
        public async Task<StudentCurrentMedication?> DeletemedicationAsync(int id)
        {
            var medication = await _context.medications.FirstOrDefaultAsync(c => c.CurrentMedicationId == id);
            if (medication is null) return null;

            _context.medications.Remove(medication);
            await _context.SaveChangesAsync();
            return medication;

        }
        public async Task<StudentCurrentMedication> UpdatemedicationAsync(int medicationId, StudentCurrentMedication medication)
        {
            StudentCurrentMedication dbcurrentmedication = await _context.medications.FindAsync(medicationId);
            if (dbcurrentmedication == null) return null;

            dbcurrentmedication.MedicationName = medication.MedicationName;
            dbcurrentmedication.MedicationDosage = medication.MedicationDosage;
            dbcurrentmedication.MedicationFrequency = medication.MedicationFrequency;
            dbcurrentmedication.MedicationStartDate = medication.MedicationStartDate;
            dbcurrentmedication.MedicationEndDate = medication.MedicationEndDate;
            dbcurrentmedication.Description = medication.Description;
            // dbcurrentmedication.MedicationNotes = medication.MedicationNotes;
            //dbcurrentmedication.MedicationNotesName = medication.MedicationNotesName;
            // Only update if a new file was uploaded
            if (medication.MedicationNotes != null && medication.MedicationNotes.Length > 0)
            {
                dbcurrentmedication.MedicationNotes = medication.MedicationNotes;
            }

            if (!string.IsNullOrEmpty(medication.MedicationNotesName))
            {
                dbcurrentmedication.MedicationNotesName = medication.MedicationNotesName;
            }
            await _context.SaveChangesAsync();

            return dbcurrentmedication;
        }

    }
}

