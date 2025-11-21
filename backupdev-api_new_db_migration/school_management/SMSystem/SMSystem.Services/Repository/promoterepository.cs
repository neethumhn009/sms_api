using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.GradebookDTO;
using SMSystem.Entity.ModelDTO.promotiondto;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace SMSystem.Services.Repository
{
   public  class promoterepository:promoteinterface
    { 
        private readonly ApplicationDbContext _context;
        private readonly StudentInterface _student;
        private readonly DivisionInterface _division;
        private readonly ClassInterface _classes;
        public promoterepository(ApplicationDbContext context, DivisionInterface division, ClassInterface classes, StudentInterface student)
        {
            _context = context;
            _classes = classes;
            _division = division;
           
        }
        public async Task<List<Student>> GetStudentsByAcademicYearClassDivisionAsync(int academicYearId, int classId, int divisionId)
        {
            // Only fetch students still in this class and division, not promoted
            var studentsInClass = await _context.Students
                .Include(s => s.studentsresults)
                .Include(s => s.Class)
                .Include(s => s.Division)
                .Where(s => s.AcademicYearId == academicYearId
                            && s.ClassId == classId
                            && s.DivisionId == divisionId
                            && !s.IsDeleted)
                .ToListAsync();

            return studentsInClass;
        }

        public async Task<List<Student>> GetStudentsByIdsAsync(List<int> studentIds)
        {
            return await _context.Students
                .Include(s => s.Class)      // Include current class info
                .Include(s => s.Division)   // Include current division info
                .Include(s => s.AcademicYear)
                .Where(s => studentIds.Contains(s.StudentId) && !s.IsDeleted)
                .ToListAsync();
        }
        private string CalculateNextClass(string currentClassName)
        {
            currentClassName = currentClassName.Trim().ToUpper();

            if (currentClassName == "LKG")
                return "UKG";
            if (currentClassName == "UKG")
                return "1";

            // Try to extract any digit from the string (e.g., "Grade1", "Class 1")
            var numberMatch = System.Text.RegularExpressions.Regex.Match(currentClassName, @"\d+");

            if (numberMatch.Success && int.TryParse(numberMatch.Value, out int classNumber))
            {
                return (classNumber + 1).ToString();
            }

            return "Next Class";
        }

        public async Task<List<Promotion>> PromoteStudentsAsync(Addpromotiondto dto)
        {  
            List<Promotion> promotions = new List<Promotion>();

            bool fromAcademicYearExists = await _context.AcademicYear.AnyAsync(a => a.AcademicYearId == dto.FromAcademicYear);
            bool toAcademicYearExists = await _context.AcademicYear.AnyAsync(a => a.AcademicYearId == dto.ToAcademicYear);

            bool fromClassExists = await _context.Classes.AnyAsync(c => c.ClassId == dto.FromClassId);
            bool toClassExists = await _context.Classes.AnyAsync(c => c.ClassId == dto.ToClassId);
            bool fromDivisionExists = await _context.Divisions.AnyAsync(d => d.DivisionId == dto.FromDivisionId);
            //bool toDivisionExists = await _context.Divisions.AnyAsync(d => d.DivisionId == toDivisionId);
            // Prevent same academic year promotion
            if (dto.FromAcademicYear == dto.ToAcademicYear)
                throw new Exception("Students cannot be promoted to the same academic year.");
            if (!fromAcademicYearExists )
                throw new KeyNotFoundException("provided fromacademic year do not exist.");

            if (!toAcademicYearExists)
                throw new KeyNotFoundException("provided toacademic year do not exist.");


            if (!fromClassExists )
                throw new KeyNotFoundException(" provided fromclassesExists do not exist.");

            if (!toClassExists)
            
                throw new KeyNotFoundException(" provided toclassesExists do not exist.");


            if (!fromDivisionExists )
                throw new KeyNotFoundException("provided fromdivisions do not exist.");

            //if (!toDivisionExists)
            //    throw new KeyNotFoundException("provided todivisions do not exist");
            //// Fetch class names to determine promotion validity
            var fromClass = await _context.Classes.FindAsync(dto.FromClassId);
            var toClass = await _context.Classes.FindAsync(dto.ToClassId);

            string expectedNextClass = CalculateNextClass(fromClass.Name);
            if (expectedNextClass != toClass.Name)
                throw new Exception($"Invalid promotion: Students from Class'{fromClass.Name}' can only be promoted to Class'{expectedNextClass}', not to Class '{toClass.Name}'.");

            foreach (var studentInfo in dto.Students)
            {
                int studentId = studentInfo.StudentId;
                int toDivisionId = studentInfo.ToDivisionId;
                var student = await _context.Students.FindAsync(studentId);
                if (student == null)
                    throw new Exception($"Student ID {studentId} not found.");

                // Validate if student belongs to the given FromClassId and FromDivisionId
                if (student.ClassId != dto.FromClassId || student.DivisionId != dto.FromDivisionId)
                    throw new KeyNotFoundException($"Student ID {studentId} does not belong to Class ID {dto.FromClassId} and Division ID {dto.FromDivisionId}.");

                bool toDivisionExists = await _context.Divisions.AnyAsync(d => d.DivisionId == toDivisionId);
                if (!toDivisionExists)
                    throw new KeyNotFoundException($"Destination Division ID {toDivisionId} does not exist.");
                //  Check if division belongs to the given class
                bool isDivisionUnderClass = await _context.Divisions
                    .AnyAsync(d => d.DivisionId == toDivisionId && d.ClassId == dto.ToClassId);
                if (!isDivisionUnderClass)
                    throw new KeyNotFoundException($"Invalid division assignment: Division ID {toDivisionId} is not part of Class ID {dto.ToClassId}.");


                bool isDuplicatePromotion = await _context.promotion.AnyAsync(p =>
       p.studentId == studentId &&
       p.fromAcademicyear == dto.FromAcademicYear &&
       p.fromClassId == dto.FromClassId &&
       p.fromDivisionId == dto.FromDivisionId &&
       p.ToAcademicyear == dto.ToAcademicYear &&
       p.ToClassId == dto.ToClassId &&
       p.ToDivisionId == toDivisionId);

                if (isDuplicatePromotion)
                    throw new KeyNotFoundException($"Student ID {studentId} has already been promoted from the same academic year, class, and division.");
                // Create and save Promotion record
                var promotion = new Promotion
                {
                    studentId = student.StudentId,
                    fromAcademicyear = student.AcademicYearId,
                    fromClassId = student.ClassId,
                    fromDivisionId = student.DivisionId,
                    ToAcademicyear= dto.ToAcademicYear,
                    ToClassId = dto.ToClassId,
                    ToDivisionId = toDivisionId
                };

                promotions.Add(promotion);
                _context.promotion.Add(promotion);

                // Update Student Table
                student.AcademicYearId = dto.ToAcademicYear;
                student.ClassId = dto.ToClassId;
                student.DivisionId = toDivisionId;
            }

            await _context.SaveChangesAsync();
            return promotions;
        }
        public async Task<List<Student>> GetStudentsBySchoolAndAcademicYearWithPromotionAsync(int schoolId, int academicYearId)
        {
            var students = await _context.Students
                .Include(s => s.Class)
                .Include(s => s.Division)
                .Where(s => s.SchoolId == schoolId
                            && s.AcademicYearId == academicYearId
                            && !s.IsDeleted)
                .ToListAsync();

            return students;
        }

    }

}



