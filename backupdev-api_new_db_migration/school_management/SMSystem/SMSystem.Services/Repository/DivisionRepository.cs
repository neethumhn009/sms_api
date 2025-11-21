using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Services.Interfaces;
using SMSystem.Entity.Models;

namespace SMSystem.Repository
{
    public class DivisionRepository : DivisionInterface
    {
        private readonly ApplicationDbContext _context;

        public DivisionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Division> CreateDivisionAsync(int ClassId, Division division)
        {
            if (division is null)
            {

                throw new ArgumentNullException($"Division null error {nameof(division)}");
            }
            // Check if the ClassId exists in the Classes table
            var classExists = await _context.Classes.FirstOrDefaultAsync(c => c.ClassId == ClassId);
            if (classExists is null)
            {
                throw new Exception($"Class with ID {ClassId} does not exist.");
            }
            // Check if a division with the same name already exists for this class
            var duplicateDivision = await _context.Divisions
                .AnyAsync(d => d.ClassId == ClassId && d.Name == division.Name);

            // If a duplicate is found, throw an exception
            if (duplicateDivision)
            {
                throw new KeyNotFoundException($"Division '{division.Name}' already exists for Class ID {ClassId}.");
            }

            division.ClassId = ClassId;
            Console.WriteLine($"Division Class Id => {division.ClassId}");
            await _context.Divisions.AddAsync(division);
            await _context.SaveChangesAsync();
            return division;
        }

        public async Task<Division?> DeleteDivisionAsync(int Id)
        {
            var divi = await _context.Divisions.FirstOrDefaultAsync(d => d.DivisionId == Id);
            if (divi is null) return null;
            
            _context.Divisions.Remove(divi);
            await _context.SaveChangesAsync();
            return divi;
        }

        public async Task<Division?> GetDivisionByIdAsync(int Id)
        {
            var division = await _context.Divisions.FirstOrDefaultAsync(d => d.DivisionId == Id);
            if (division is null) return null;

            return division;

        }

        public async Task<IEnumerable<Division>> GetDivisionsAsync(int ClassId)
        {
            // filtering the Division by Class
            var filteredDivision = await _context.Divisions.Where(d => d.ClassId == ClassId).ToListAsync();
            Console.WriteLine("Filtered Division: ", filteredDivision);
            return filteredDivision;
        }

        public async Task<Division?> UpdateDivisionAsync(int Id, Division division)
        {
            var divi = await _context.Divisions.FirstOrDefaultAsync(d => d.DivisionId == Id);
            if (divi is null) return null;
            // Check if the class Id exists for the division being updated
            var classId = divi.ClassId; // Assuming the Division has a property ClassId to relate to a Class

            // Check if a division with the same name exists in the same class and is not the current division
            var existingDivision = await _context.Divisions
                .AnyAsync(d => d.Name == division.Name && d.ClassId == classId && d.DivisionId != Id);

            // If such a division exists, throw an exception
            if (existingDivision)
            {
                throw new KeyNotFoundException($"A division with the name '{division.Name}' already exists in the same class.");
            }

            divi.Name = division.Name;
            await _context.SaveChangesAsync();
            return divi;

        }
    }
}
