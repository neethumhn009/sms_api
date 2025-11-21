using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class AcademicBackgroundRepository : IAcademicBackground
    {
        private readonly ApplicationDbContext _context;
       
        public AcademicBackgroundRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<AcademicBackground> CreateAcademicBackgroundAsync(AcademicBackground academicBackground)
        {
            // Validate StudentId
            var studentExists = await _context.Students.FirstOrDefaultAsync(s => s.StudentId == academicBackground.StudentId);
            if (studentExists is null) return null;

            // Validate ExtraCurricularIds
            var extraCurricularIds = academicBackground.ExtraCurriculars.Select(ec => ec.Id).ToList();
            var extraCurricularsExist = await _context.ExtraCurriculars
                .Where(ec => extraCurricularIds.Contains(ec.Id))
                .CountAsync() == extraCurricularIds.Count;
            if (!extraCurricularsExist) return null;

            // Validate SkillIds
            var skillIds = academicBackground.Skills.Select(s => s.Id).ToList();
            var skillsExist = await _context.Skills
                .Where(s => skillIds.Contains(s.Id))
                .CountAsync() == skillIds.Count;
            if (!skillsExist) return null;

            // Validate SportIds
            var sportIds = academicBackground.Sports.Select(s => s.Id).ToList();
            var sportsExist = await _context.Sports
                .Where(s => sportIds.Contains(s.Id))
                .CountAsync() == sportIds.Count;
            if (!sportsExist) return null;

            // Attach the existing entities to the context
            foreach (var extraCurricular in academicBackground.ExtraCurriculars)
            {
                _context.Entry(extraCurricular).State = EntityState.Unchanged;
            }

            foreach (var skill in academicBackground.Skills)
            {
                _context.Entry(skill).State = EntityState.Unchanged;
            }

            foreach (var sport in academicBackground.Sports)
            {
                _context.Entry(sport).State = EntityState.Unchanged;
            }

            AcademicBackground? createdAcademicBackground = (await _context.AcademicBackgrounds.AddAsync(academicBackground)).Entity;
            await _context.SaveChangesAsync();
            createdAcademicBackground = await _context.AcademicBackgrounds
                                        .Include(ab => ab.Student)                      // Include Student
                                        .Include(ab => ab.ExtraCurriculars)             // Include ExtraCurriculars
                                        .Include(ab => ab.Skills)                       // Include Skills
                                        .Include(ab => ab.Sports)                       // Include Sports
                                        .FirstOrDefaultAsync(ab => ab.Id == createdAcademicBackground.Id);
            if (createdAcademicBackground == null) return null;
            return createdAcademicBackground;
        }

        public async Task<AcademicBackground?> DeleteAcademicBackgroundAsync(int Id, int StudentId)
        {
            var studentExists = await _context.Students.AsNoTracking().AnyAsync(s => s.StudentId == StudentId);
            if (!studentExists) return null;

            var academicBackground = await _context.AcademicBackgrounds
                                        .Include(ab => ab.ExtraCurriculars)
                                        .Include(ab => ab.Skills)
                                        .Include(ab => ab.Sports)
                                        .FirstOrDefaultAsync(ab => ab.Id == Id);

            if (academicBackground is null) return null;
            
            _context.Remove(academicBackground);
            await _context.SaveChangesAsync();
            return academicBackground;
        }

        public async Task<AcademicBackground?> GetAcademicBackgroundByIdAsync(int Id)
        {
            var academicBakcground = await _context.AcademicBackgrounds
                .Include(ab => ab.Student)
                .Include(ab => ab.ExtraCurriculars)
                .Include(ab => ab.Skills)
                .Include(ab => ab.Sports)
                .FirstOrDefaultAsync(ab => ab.Id == Id);

            if (academicBakcground is null) return null;
            return academicBakcground;
        }

        public async Task<AcademicBackground?> GetAcademicBackgroundByStudent(int StudentId)
        {
            var academicBakcground = await _context.AcademicBackgrounds
                .Include(ab => ab.Student)
                .Include(ab => ab.ExtraCurriculars)
                .Include(ab => ab.Skills)
                .Include(ab => ab.Sports)
                .FirstOrDefaultAsync(ab => ab.StudentId == StudentId);
            if (academicBakcground is null) return null;
            return academicBakcground;
        }

        public async Task<IEnumerable<AcademicBackground>> GetAllAsync()
        {
            return await _context.AcademicBackgrounds
                .Include(ab => ab.Student)
                .Include(ab => ab.ExtraCurriculars)
                .Include(ab => ab.Skills)
                .Include(ab => ab.Sports)
                .ToListAsync();

        }

        public async Task<AcademicBackground?> UpdateAcademicBackgroundAsync(int id, int studentId, AcademicBackground academicBackground)
        {
            // Fetch the existing AcademicBackground entity from the database including related entities
            var academicBackgroundDB = await _context.AcademicBackgrounds
                .Include(ab => ab.ExtraCurriculars)
                .Include(ab => ab.Skills)
                .Include(ab => ab.Sports)
                .FirstOrDefaultAsync(ab => ab.Id == id);

            // If the entity does not exist, return null
            if (academicBackgroundDB == null) return null;

            // Validate if the StudentId exists in the Students table
            var studentExists = await _context.Students.AsNoTracking().AnyAsync(s => s.StudentId == studentId);
            if (!studentExists) return null;

            // Extract the Ids of ExtraCurricular entities from the input AcademicBackground
            var extraCurricularIds = academicBackground.ExtraCurriculars.Select(ec => ec.Id).ToList();
            // Check if all ExtraCurricular Ids exist in the database
            var extraCurricularsExist = await _context.ExtraCurriculars.AsNoTracking()
                .Where(ec => extraCurricularIds.Contains(ec.Id))
                .CountAsync() == extraCurricularIds.Count;
            if (!extraCurricularsExist) return null;

            // Extract the Ids of Skill entities from the input AcademicBackground
            var skillIds = academicBackground.Skills.Select(s => s.Id).ToList();
            // Check if all Skill Ids exist in the database
            var skillsExist = await _context.Skills.AsNoTracking()
                .Where(s => skillIds.Contains(s.Id))
                .CountAsync() == skillIds.Count;
            if (!skillsExist) return null;

            // Extract the Ids of Sport entities from the input AcademicBackground
            var sportIds = academicBackground.Sports.Select(s => s.Id).ToList();
            // Check if all Sport Ids exist in the database
            var sportsExist = await _context.Sports.AsNoTracking()
                .Where(s => sportIds.Contains(s.Id))
                .CountAsync() == sportIds.Count;
            if (!sportsExist) return null;

            // Update the OtherInterest field of the existing entity
            academicBackgroundDB.OtherInterest = academicBackground.OtherInterest;

            // Clear existing relationships to ensure no conflicts with EF Core tracking
            academicBackgroundDB.ExtraCurriculars.Clear();
            academicBackgroundDB.Skills.Clear();
            academicBackgroundDB.Sports.Clear();

            // Fetch and attach new ExtraCurricular entities from the database
            var newExtraCurriculars = await _context.ExtraCurriculars
                .Where(ec => extraCurricularIds.Contains(ec.Id))
                .ToListAsync();
            foreach (var extraCurricular in newExtraCurriculars)
            {
                // Add each fetched entity to the existing AcademicBackground
                academicBackgroundDB.ExtraCurriculars.Add(extraCurricular);
            }

            // Fetch and attach new Skill entities from the database
            var newSkills = await _context.Skills
                .Where(s => skillIds.Contains(s.Id))
                .ToListAsync();
            foreach (var skill in newSkills)
            {
                // Add each fetched entity to the existing AcademicBackground
                academicBackgroundDB.Skills.Add(skill);
            }

            // Fetch and attach new Sport entities from the database
            var newSports = await _context.Sports
                .Where(s => sportIds.Contains(s.Id))
                .ToListAsync();
            foreach (var sport in newSports)
            {
                // Add each fetched entity to the existing AcademicBackground
                academicBackgroundDB.Sports.Add(sport);
            }

            // Mark the existing AcademicBackground entity as modified
            _context.Entry(academicBackgroundDB).State = EntityState.Modified;

            // Save changes to the database
            await _context.SaveChangesAsync();

            // Return the updated AcademicBackground entity
            return academicBackgroundDB;
        }



    }
}
