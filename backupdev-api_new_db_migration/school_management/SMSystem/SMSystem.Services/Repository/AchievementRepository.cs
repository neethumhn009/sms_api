using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AchievementDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class AchievementRepository : AchievementInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly StudentInterface _student;

        public AchievementRepository(ApplicationDbContext context, StudentInterface student)
        {
            _context = context;
            _student = student;
        }
        public async Task<StudentAchievement> Createachievementasync( StudentAchievement achievement)
        {
            var stud = await _context.Students.FirstOrDefaultAsync(c => c.StudentId == achievement.students_id);
            if (stud == null)
            {

                throw new KeyNotFoundException("student not found");
            }
            School? school = await _context.Schools.FindAsync(achievement.schoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");

            AcademicYear? acade = await _context.AcademicYear.FindAsync(achievement.academicyearId);
            if (acade == null) throw new KeyNotFoundException("AcademicYear Not found");
            // Validate that achievement date is greater than or equal to academic year start date
            //if (achievement.achievementdate < acade.StartDate)
            //{
            //    throw new KeyNotFoundException("Achievement date must be on or after the academic year's start date.");
            //}

            await _context.studentachievement.AddAsync(achievement);
            await _context.SaveChangesAsync();
            Console.WriteLine($"New Achievement ID: {achievement.achievement_Id}");
            return achievement;

        }
        public async Task<List<StudentAchievement>> GetStudentsWithAchievementsByIdAsync(int studentId, int schoolId, int academicyearId)
        {
            var stud = await _context.Students.FirstOrDefaultAsync(c => c.StudentId == studentId);
            if (stud == null)
            {

                throw new KeyNotFoundException("StudentId is not found");
            }
            // Check if the school exists
            var school = await _context.Schools.FirstOrDefaultAsync(c => c.Id == schoolId);
            if (school == null)
            {
                throw new KeyNotFoundException("SchoolId is not found.");
            }

            // Check if the academic year exists
            var academicYear = await _context.AcademicYear.FirstOrDefaultAsync(c => c.AcademicYearId == academicyearId);
            if (academicYear == null)
            {
                throw new KeyNotFoundException("AcademicYearId is not found.");
            }

            return await _context.studentachievement
     .Where(a => a.students_id == studentId && a.schoolId == schoolId &&
                 (a.academicyearId == academicyearId || a.academicyearId == null))
     .Include(a => a.students)
     .Include(a => a.AcademicYear)
     .Include(a => a.School)
     .ToListAsync();

        }
        public async Task<List<teacherstudentachievementdto>> GetStudentsByTeachersIdAsync(string teacherId)
        {
            var achievements = await _context.studentachievement
                .Where(sa => _context.Assignteachers
                    .Any(at => at.teacher_id == teacherId &&
                               at.class_id == sa.students.ClassId &&
                               at.div_id == sa.students.DivisionId))
                .Select(sa => new teacherstudentachievementdto
                {
                    AchievementId = sa.achievement_Id,
                    classId=sa.students.Class.ClassId,
                    classname=sa.students.Class.Name,
                    divisionId=sa.students.Division.DivisionId,
                    divisionname=sa.students.Division.Name,
                    StudentId = sa.students_id,
                    StudentName = sa.students.FirstName
                         + (string.IsNullOrEmpty(sa.students.MiddelName) ? "" : " " + sa.students.MiddelName)
                         + (string.IsNullOrEmpty(sa.students.LastName) ? "" : " " + sa.students.LastName),
                    Admissionprefix = sa.students.AdmissionPrefix,
                    Admissionnumber = sa.students.AdmissionNumber,
                    Studentcodeprefix = sa.students.StudentCodePrefix,
                    Studentcodenumber = sa.students.StudentCodeNumber,
                    AchievementName = sa.achievementName,
                    AchievementDetails = sa.achievementdetails,
                    AchievementDate = sa.achievementdate,
                    AchievementCertificates = sa.AchievementCertificates
                })
                .ToListAsync();

            return achievements;
        }


        public async Task<StudentAchievement?> UpdateAchievement(int acheivementId, StudentAchievement modelDto)
        {
            var existingData = await _context.studentachievement.Include(a=>a.students)
            .FirstOrDefaultAsync(a => a.achievement_Id == acheivementId && a.students_id == modelDto.students_id && a.schoolId == modelDto.schoolId);

            if (existingData == null)
            {
                return null;
            }

            existingData.achievementName = modelDto.achievementName;
            existingData.achievementdetails = modelDto.achievementdetails;
            existingData.achievementdate = modelDto.achievementdate;
            
            if (!string.IsNullOrWhiteSpace(modelDto.AchievementCertificates))
            {
                existingData.AchievementCertificates = modelDto.AchievementCertificates;
            }


            await _context.SaveChangesAsync();

            return existingData;

        }

        public async Task<string?> DeleteAchievement(int acheivementId)
        {
            var existingData = await _context.studentachievement
           .FindAsync( acheivementId);

            if (existingData == null)
            {
                return null;
            }

            _context.studentachievement.Remove(existingData);
            await _context.SaveChangesAsync();
            return "Achievement Deleted";
        }
        public async Task<List<StudentAchievement>> GetStudentAchievementsAsync(int classId, int divisionId, int schoolId)
        {
            return await _context.studentachievement
                .Include(sa => sa.students)
                .Include(sa => sa.AcademicYear)
                .Include(sa => sa.School)
                .Where(sa => sa.students.ClassId == classId && sa.students.DivisionId == divisionId && sa.schoolId == schoolId)
                .ToListAsync();
        }
        public async Task<List<StudentAchievement>> GetStudentAchievementsByAcademicYearAsync(int classId, int divisionId, int academicYearId, int schoolId)
        {
            return await _context.studentachievement
                .Include(sa => sa.students)
                .Include(sa => sa.AcademicYear)
                .Include(sa => sa.School)
                .Where(sa => sa.students.ClassId == classId
                            && sa.students.DivisionId == divisionId
                            && sa.AcademicYear.AcademicYearId == academicYearId
                            && sa.schoolId == schoolId)
                .ToListAsync();
        }
        public async Task<List<achievstudentDto>> GetStudentsByTeacherIdAsync(string teacherId)
        {
            var teacher = await _context.Users
       .FirstOrDefaultAsync(t => t.Id == teacherId);

            if (teacher == null)
                throw new KeyNotFoundException("TeacherId does not exist");

            var students = await (
     from s in _context.Students
     join a in _context.Assignteachers
         on new { s.ClassId, s.DivisionId }
         equals new { ClassId = (int?)a.class_id, DivisionId = (int?)a.div_id }
     where a.teacher_id == teacherId && !s.IsDeleted
     select new achievstudentDto
     {
         StudentId = s.StudentId,
         Name = s.FirstName + " " + (s.MiddelName ?? "") + " " + s.LastName
     }
 ).ToListAsync();



            if (!students.Any())
                throw new KeyNotFoundException("Provided teacher has no students assigned");

            return students;
        }

        public async Task<List<studentnamedetail>>GetstudentIdclass(string studentname)
        {
            var nameParts = studentname.Trim().Split(" ");

            if (nameParts.Length < 2)
            {
                return null; // Invalid input, must have at least first and last name
            }

            string firstName = nameParts[0];
            string lastName = nameParts[^1]; // Last element in the array
            string? middleName = nameParts.Length > 2
                                 ? string.Join(" ", nameParts.Skip(1).Take(nameParts.Length - 2))
                                 : null;
            var stud = await _context.Students.Where(s => s.FirstName == firstName && s.MiddelName == middleName && s.LastName == lastName)
                .Select(s => new studentnamedetail
                {
                    Admissionprefix = s.AdmissionPrefix,
                    Admissionnumber = s.AdmissionNumber,
                    Studentcodeprefix = s.StudentCodePrefix,
                    Studentcodenumber = s.StudentCodeNumber,
                    classid = s.ClassId,
                    classname = s.Class.Name,
                    divid = s.DivisionId,
                    divisionname = s.Division.Name,
                }).ToListAsync();
            return stud;
        }
    }
}

