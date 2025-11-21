using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Services.Interfaces;
using SMSystem.Entity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using SMSystem.Entity.Security;
using Newtonsoft.Json;
using SMSystem.Entity.ModelDTO.AssignTeacherDTO;
using SMSystem.Services.Mappers;


namespace SMSystem.Services.Repository
{
    public class AssignteacherRepository : AssignteacherInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly DivisionInterface _division;
        private readonly ClassInterface _classes;
        private readonly UserManager<Applicationuser> _userManager;

        public AssignteacherRepository(ApplicationDbContext context, DivisionInterface division, ClassInterface classes, UserManager<Applicationuser> userManager)
        {
            _context = context;
            _classes = classes;
            _division = division;
            _userManager = userManager;
        }

        public async Task<List<GetAssignedTeachersDTO>> GetAssignedClassTeachersBySchoolAsync(int schoolId)
        {
            var result = await _context.Assignteachers
                .Where(at => at.SchoolId == schoolId)
                .Include(at => at.Class)
                .Include(at => at.division)
                .Include(at => at.teacher)
                .ThenInclude(t => t.TeacherSubject)
                .GroupBy(at => new
                {
                    at.teacher.Id,
                    at.teacher.FirstName,
                    at.teacher.MiddleName,
                    at.teacher.LastName,
                    at.teacher.Email
                })
                .Select(group => new GetAssignedTeachersDTO
                {
                    TeacherName = $"{group.Key.FirstName} {(string.IsNullOrEmpty(group.Key.MiddleName) ? "" : group.Key.MiddleName + " ")}{group.Key.LastName}".Trim(),
                    TeacherEmail = group.Key.Email,
                    Subjects = group.SelectMany(g => g.teacher.TeacherSubject.Select(ts => ts.Subject.Name)).Distinct().ToList(),
                    AssignedClasses = group.Select(g => $"{g.Class.Name}{g.division.Name}").Distinct().ToList(),
                   CreatedDateTime = group.Min(g => g.CreatedDate).Value.ToString("dd/MM/yy 'at' HH:mm"),
                    ClassesTaken = _context.TeacherClasses
                        .Where(tc => tc.TeacherId == group.Key.Id)
                        .Select(tc => $"{tc.Class.Name} {tc.Division.Name}")
                        .Distinct()
                        .ToList()
                })
                .ToListAsync();

            return result;
        }

        public async Task<AssignTeacher?> GetAssignteacherByIdAsync(int id)
        {
            var classTeacher = await _context.Assignteachers.Include(t => t.Class)       // Include Class entity
        .Include(t => t.division)    // Include Division entity

        .Include(t => t.teacher).FirstOrDefaultAsync(a => a.assign_teacherId == id);
            if (classTeacher == null)
            {
                throw new Exception("Assignteacher with Id not found");
            }
            return classTeacher;
        }

        public async Task<List<AssignTeacher>> CreateAssignTeacherAsync(CreateAssignDTO assignDTO)
        {
            var newAssignments = new List<AssignTeacher>();

            // Validate SchoolId
            var schoolExists = await _context.Schools.AnyAsync(s => s.Id == assignDTO.schoolId);
            if (!schoolExists)
            {
                throw new Exception($"School with ID {assignDTO.schoolId} does not exist.");
            }

            // Validate TeacherId
            var teacherExists = await _context.Teacher.AnyAsync(t => t.Id == assignDTO.teacher_id);
            if (!teacherExists)
            {
                throw new Exception($"Teacher with ID {assignDTO.teacher_id} does not exist.");
            }

            // Process each class and its divisions
            foreach (var classDto in assignDTO.Classes)
            {
                // Validate the divisions for the given class
                var validDivisions = await _context.Divisions
                    .Where(d => d.ClassId == classDto.ClassId && classDto.DivisionIds.Contains(d.DivisionId))
                    .ToListAsync();

                foreach (var division in validDivisions)
                {
                    // Check for existing assignment
                    var existingAssignment = await _context.Assignteachers
                        .FirstOrDefaultAsync(a => a.class_id == division.ClassId && a.div_id == division.DivisionId);

                    if (existingAssignment != null)
                    {
                        throw new Exception($"A teacher is already assigned to Class ID {division.ClassId} and Division ID {division.DivisionId}.");
                    }

                    // Create a new assignment
                    var newAssignment = new AssignTeacher
                    {
                        class_id = division.ClassId,
                        div_id = division.DivisionId,
                        teacher_id = assignDTO.teacher_id,
                        SchoolId = assignDTO.schoolId
                    };

                    newAssignments.Add(newAssignment);
                }
            }

            // Save all new assignments
            await _context.Assignteachers.AddRangeAsync(newAssignments);
            await _context.SaveChangesAsync();

            return newAssignments;
        }

        public async Task<AssignTeacher?> DeleteAssignteacherAsync(int id)
        {
            var assignteacher = await _context.Assignteachers.FirstOrDefaultAsync(c => c.assign_teacherId == id);
            if (assignteacher == null)
            {
                return null;
            }

            _context.Assignteachers.Remove(assignteacher);
            await _context.SaveChangesAsync();
            return assignteacher;
        }

        public async Task<Applicationuser> GetClassTeacher(int? classId, int? divisionId)
        {
            var classTeacher = await _context.Assignteachers
                .FirstOrDefaultAsync(a => a.class_id == classId && a.div_id == divisionId);

            if (classTeacher == null)
                return null;

            var teacher = await _userManager.FindByIdAsync(classTeacher.teacher_id) ;
            return teacher;
        }
        public async Task<List<Class>> GetClassesWithDivisionsBySchoolIdAsync(int schoolId)
        {
            return await _context.Classes
                .Include(c => c.Divisions)
                .Where(c => c.SchoolId == schoolId)
                .ToListAsync();
        }
        public async Task<List<AssignedClassDivisionDTO>> GetAssignedClassesByTeacherAsync(string teacherId,int academicyearId)
        {
            var teacherProfileImage = await _context.Teacher
         .Where(t => t.Id == teacherId)
         .Select(t => t.ProfileImageName)
         .FirstOrDefaultAsync();

            var assignedClasses = await _context.Assignteachers
                .Where(at => at.teacher_id == teacherId)
                .Include(at => at.Class)
                .Include(at => at.division)
                .Select(at => new
                {
                    at.class_id,
                    at.div_id,
                    at.Class.Name,
                    DivisionName = at.division.Name,
                    StudentCount = _context.Students
                        .Count(s => s.ClassId == at.class_id && s.DivisionId == at.div_id&& !s.IsDeleted&&s.AcademicYearId==academicyearId)
                })
                .ToListAsync();

            return assignedClasses.Select(at => new AssignedClassDivisionDTO
            {
                ClassName = at.Name,
                DivisionName = at.DivisionName,
                ClassId = at.class_id,
                DivisionId = at.div_id,
                StudentCount = at.StudentCount,
                TeacherProfileImage = teacherProfileImage
            }).ToList();
            
        }
        public async Task<GetAssignTeacherDTO?> GetAssignTeacherByAssignTeacherIdAsync(int assignTeacherId)
        {
            // Get the teacher associated with the given assign_teacherId
            var teacherAssignment = await _context.Assignteachers
                .Include(a => a.teacher)
                .FirstOrDefaultAsync(a => a.assign_teacherId == assignTeacherId);

            if (teacherAssignment == null) return null;

            // Get all assignments for the same teacher
            var assignments = await _context.Assignteachers
                .Include(a => a.Class)
                .Include(a => a.division)
                .Where(a => a.teacher_id == teacherAssignment.teacher_id)
                .ToListAsync();

            var teacher = teacherAssignment.teacher;

            // Map data to the DTO
            return AssignTeacherMapper.ToGetAssignTeacherDTO(teacher, assignments);
        }
        public async Task<List<AssignTeacher>> UpdateAssignTeacherAsync(UpdateAssignDTO assignDTO)
        {
            var updatedAssignments = new List<AssignTeacher>();

            // Validate SchoolId
            var schoolExists = await _context.Schools.AnyAsync(s => s.Id == assignDTO.schoolId);
            if (!schoolExists)
            {
                throw new Exception($"School with ID {assignDTO.schoolId} does not exist.");
            }

            // Validate TeacherId
            var teacherExists = await _context.Teacher.AnyAsync(t => t.Id == assignDTO.teacher_id);
            if (!teacherExists)
            {
                throw new Exception($"Teacher with ID {assignDTO.teacher_id} does not exist.");
            }

            foreach (var classDto in assignDTO.Classes)
            {
                // Find the existing assignments for the teacher in the given class
                var existingAssignments = await _context.Assignteachers
                    .Where(a => a.teacher_id == assignDTO.teacher_id && a.class_id == classDto.ClassId)
                    .ToListAsync();

                // Find the divisions that should be removed (those not included in the new list)
                var divisionsToRemove = existingAssignments
                    .Where(a => !classDto.DivisionIds.Contains(a.div_id))
                    .ToList();

                // Remove the divisions that should no longer be assigned
                if (divisionsToRemove.Any())
                {
                    _context.Assignteachers.RemoveRange(divisionsToRemove);
                }

                // Now, update or add the new divisions
                foreach (var divisionId in classDto.DivisionIds)
                {
                    var existingAssignment = existingAssignments
                        .FirstOrDefault(a => a.div_id == divisionId);

                    if (existingAssignment != null)
                    {
                        // Update the existing assignment if needed (e.g., updating schoolId, teacher_id, etc.)
                        existingAssignment.SchoolId = assignDTO.schoolId; // Any other fields to update
                        updatedAssignments.Add(existingAssignment);
                    }
                    else
                    {
                        // Create a new assignment for the division if not found
                        var newAssignment = new AssignTeacher
                        {
                            SchoolId = assignDTO.schoolId,
                            teacher_id = assignDTO.teacher_id,
                            class_id = classDto.ClassId,
                            div_id = divisionId
                        };

                        updatedAssignments.Add(newAssignment);
                    }
                }
            }

            // Save changes to the database
            if (updatedAssignments.Any())
            {
                _context.Assignteachers.UpdateRange(updatedAssignments);
                await _context.SaveChangesAsync();
            }

            // Remove the divisions no longer assigned
            await _context.SaveChangesAsync();

            return updatedAssignments;
        }

    }


}



