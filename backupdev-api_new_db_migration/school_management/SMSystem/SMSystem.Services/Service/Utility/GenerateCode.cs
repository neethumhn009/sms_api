using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Service.Utility
{
    public class GenerateCode : IGenerateCode
    {
        private readonly ApplicationDbContext _context;
        public GenerateCode(ApplicationDbContext context)
        {
            _context = context;
        }
        private string GenerateUniqueCode( long prefixNumber, int ?numberOfDigit)
        {
            // Use D with the number of digits as padding
            return $"{prefixNumber.ToString($"D{numberOfDigit}")}";
        }

        public async Task<string> GenerateCodeAsync(School school, int role)
        {

            
            var lastData = "";

            if(role == 1) {
                
                // Optimize: fetch the highest StudentId directly to avoid large sort and fetch overhead
                lastData = await _context.Students
                    .Where(s => s.SchoolId == school.Id)
                    .OrderByDescending(s => s.StudentId)
                    .Select(s => s.StudentCodeNumber)
                    .FirstOrDefaultAsync();
            }
            else if(role == 2)
            {

                var teacherCodes = await _context.Teacher
        .Where(t => t.SchoolId == school.Id && t.TeacherCodeNumber != null)
        .Select(t => t.TeacherCodeNumber)
        .ToListAsync(); // Fetches to memory

                // Now sort them as numbers in memory
                lastData = teacherCodes
                    .OrderByDescending(code => Convert.ToInt64(code))
                    .FirstOrDefault();
            }

            // If no students exist, start from the defined starting number
            if (lastData == null)
            {
                return GenerateUniqueCode( Convert.ToInt64(school.StudentStartingNumber), school.NumberOfDigit);
            }

            // Extract the last student number from the code, ensuring no unnecessary splitting logic
            else
            {
                return GenerateUniqueCode(Convert.ToInt16(lastData) + 1, school.NumberOfDigit);
            }

        }

        public async Task<long> GetLastStudentCodeAsync(School school)
        {
            var lastCode = await _context.Students
                .Where(s => s.SchoolId == school.Id)
                .OrderByDescending(s => s.StudentId)
                .Select(s => s.StudentCodeNumber)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(lastCode))
                // Start at zero so first increment becomes starting number
                return Convert.ToInt64(school.StudentStartingNumber) - 1;

            return Convert.ToInt64(lastCode);
        }

        // ✅ Format the code with padding

    }
}

