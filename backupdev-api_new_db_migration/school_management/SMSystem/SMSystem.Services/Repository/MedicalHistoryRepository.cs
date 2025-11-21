using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class MedicalHistoryRepository : IMedicalHistory
    {
        private readonly ApplicationDbContext _context;

        public MedicalHistoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<MedicalHistory> CreateMedcalHistory(int studentId, MedicalHistory medicalHistory)
        {
            var student = await _context.Students.FindAsync(studentId);
            if (student == null) return null;

            medicalHistory.Student = student;
            _context.MedicalHistories.Add(medicalHistory);
            await _context.SaveChangesAsync();
            return medicalHistory;

        }

        public async Task<MedicalHistory> GetMedcalHistoryDetails(int medicalHistoryId)
        {
            return await _context.MedicalHistories.FindAsync(medicalHistoryId);

        }

        public async Task<List<MedicalHistory>> GetStudentMedicalHistoryAsync(int studentId)
        {
            var medicalHistories = await _context.MedicalHistories
                                    .Where(mh => mh.StudentId == studentId)
                                    .ToListAsync();
            return medicalHistories;
        }

        public async Task<MedicalHistory> UpdateMedcalHistory(int medicalHistoryId, MedicalHistory medicalHistory)
        {
            MedicalHistory dbMedicalHistory = await _context.MedicalHistories.FindAsync(medicalHistoryId);
            if (dbMedicalHistory == null) return null;

            dbMedicalHistory.ConditionName = medicalHistory.ConditionName;
            dbMedicalHistory.MedicalReport = medicalHistory.MedicalReport;
            dbMedicalHistory.is_personal_recommendation_need = medicalHistory.is_personal_recommendation_need;
            dbMedicalHistory.CurrentStatus = medicalHistory.CurrentStatus;

            await _context.SaveChangesAsync();

            return dbMedicalHistory;

        }
        public async Task<string?> DeleteMedicalHistoryAsync(int id)
        {
            var existingData = await _context.MedicalHistories.FindAsync(id);
            if (existingData == null)
            {
                return null; // Return null if not found
            }

            _context.MedicalHistories.Remove(existingData);
            await _context.SaveChangesAsync(); // Save changes to the database

            return "Medical History Deleted Successfully";
        }
    }
}

