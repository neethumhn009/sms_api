using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Service.Utility
{
    public class GenerateStudentAdmissionNumber : IGenerateStudentAdmissionNumber
    {
        private readonly ApplicationDbContext _context;
        public GenerateStudentAdmissionNumber(ApplicationDbContext context)
        {
            _context = context;
        }
        private string GenerateAdmissionNumber(long admissionNumber, int numberOfDigits)
        {
            // Ensure the numberOfDigits is greater than 0 to avoid invalid ToString format
            if (numberOfDigits <= 0)
            {
                throw new ArgumentException("Number of digits must be greater than 0.");
            }

            // Admission number padded to match the number of digits
            return admissionNumber.ToString($"D{numberOfDigits}");
        }

        public async Task<string?> GenerateAdmissionNumberAsync(School school)
        {
            // Find last admission number if exists
            var lastAdmissionNumberStr = await _context.Students
                .Where(s => s.SchoolId == school.Id && !string.IsNullOrWhiteSpace(s.AdmissionNumber))
                .Select(s => s.AdmissionNumber)
                .OrderByDescending(an => an)
                .FirstOrDefaultAsync();

            long newAdmissionNumber;

            if (!string.IsNullOrWhiteSpace(lastAdmissionNumberStr))
            {
                // Convert last number to long safely
                if (!long.TryParse(lastAdmissionNumberStr, out var lastNumber))
                    lastNumber = 0;

                newAdmissionNumber = lastNumber + 1;
            }
            else
            {
                // No previous number found — use starting number if provided
                if (!school.AdmissionStartingNumber.HasValue)
                {
                    // No starting number configured → skip generation
                    return null;
                }

                newAdmissionNumber = school.AdmissionStartingNumber.Value;
            }

            // Format number using NumberOfDigit (if provided)
            return GenerateAdmissionNumber(newAdmissionNumber, school.NumberOfDigit ?? 0);
        }

    }

}
