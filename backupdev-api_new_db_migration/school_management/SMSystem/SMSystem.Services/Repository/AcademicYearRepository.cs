using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AcademicYearDTO;
using SMSystem.Entity.ModelDTO.StudentDTO;
using SMSystem.Entity.ModelDTO.StudentFeeDTO;

using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class AcademicYearRepository : AcademicYearInterface
    {
        private readonly ApplicationDbContext _context;

        // Constructor
        public AcademicYearRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<AcademicYear> CreateAcademicYearAsync(AcademicYear _AcademicYear)
        {
            School? school = await _context.Schools.FindAsync(_AcademicYear.SchoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");
            await _context.AcademicYear.AddAsync(_AcademicYear);
            await _context.SaveChangesAsync();
            return _AcademicYear;
        }

        public async Task<AcademicYear?> DeleteAcademicYearAsync(int id)
        {
            var cls = await _context.AcademicYear.FirstOrDefaultAsync(c => c.AcademicYearId == id);
            if (cls is null) return null;

            _context.AcademicYear.Remove(cls);
            await _context.SaveChangesAsync();
            return cls;

        }

        public async Task<List<AcademicYear>> GetAllAsync(int schoolId)
        {

            return await _context.AcademicYear.Where(c => c.SchoolId == schoolId).ToListAsync();

        }

        public async Task<AcademicYear?> GetAcademicYearByIdAsync(int id)
        {
            var cls = await _context.AcademicYear.FirstOrDefaultAsync(c => c.AcademicYearId == id);

            if (cls == null) return null;

            return cls;

        }

        public async Task<AcademicYear?> UpdateAcademicYearAsync(int Id, AcademicYear Academic)
        {
            var dbAcademicYear = await _context.AcademicYear.FirstOrDefaultAsync(s => s.AcademicYearId == Id);
            if (dbAcademicYear is null) return null;

            dbAcademicYear.SchoolId = Academic.SchoolId;
            dbAcademicYear.StartDate = Academic.StartDate;
            dbAcademicYear.EndDate = Academic.EndDate;
            dbAcademicYear.NumberofTerms = Academic.NumberofTerms;
            dbAcademicYear.Description = Academic.Description;
            await _context.SaveChangesAsync();
            return dbAcademicYear;
        }

        public async Task<(AcademicYear selected, AcademicYear currentlyActive)> GetAcademicYearsForActivationAsync(int academicYearId, int schoolId)
        {
            var academicYears = await _context.AcademicYear
                .Where(ay => ay.SchoolId == schoolId)
                .ToListAsync();

            var currentlyActive = academicYears.FirstOrDefault(ay => ay.IsCurrentlyActive);
            var selected = academicYears.FirstOrDefault(ay => ay.AcademicYearId == academicYearId);

            if (selected == null)
                throw new Exception("Academic Year not found");

            return (selected, currentlyActive);
        }

        public async Task<AcademicYear> ActivateAcademicYearAsync(int academicYearId, int schoolId)
        {
            var academicYears = await _context.AcademicYear
                .Where(ay => ay.SchoolId == schoolId)
                .ToListAsync();

            var selected = academicYears.FirstOrDefault(ay => ay.AcademicYearId == academicYearId);
            if (selected == null)
                throw new Exception("Academic Year not found");

            foreach (var ay in academicYears)
            {
                ay.IsCurrentlyActive = false;
            }

            selected.IsCurrentlyActive = true;
            await _context.SaveChangesAsync();

            return selected;
        }

        public async Task<AcademicYear> DeactivateAcademicYearAsync(int academicYearId, int schoolId)
        {
            var academicYear = await _context.AcademicYear
                .FirstOrDefaultAsync(ay => ay.AcademicYearId == academicYearId && ay.SchoolId == schoolId);

            if (academicYear == null)
                throw new Exception("Academic Year not found");

            if (!academicYear.IsCurrentlyActive)
                throw new Exception("This academic year is already inactive.");

            academicYear.IsCurrentlyActive = false;
            await _context.SaveChangesAsync();

            return academicYear;
        }



        public async Task<AcademicYear> GetAcademicYearWithFeeDetailsAsync(int academicYearId)
        {
            var dbAcademicYear = await _context.AcademicYear
                .Include(a => a.FeeType)
                .Include(a => a.PaymentType)
                .Include(a => a.Income)
                .Include(a => a.Expenses)
                .FirstOrDefaultAsync(a => a.AcademicYearId == academicYearId);

            if (dbAcademicYear == null)
                throw new KeyNotFoundException("Fee Type not found.");
            return dbAcademicYear;
        }

        public async Task<IList<GetStudentListByAcademicYearResponseDTO>> GetStudentListByAcademicYearAsync(int academicYearId, [FromBody] GetStudentListByAcademicYearRequestDTO requestDTO)
        {
            var academicYear = await _context.AcademicYear.FirstOrDefaultAsync(a => a.AcademicYearId == academicYearId);
            if (academicYear == null)
            {
                throw new KeyNotFoundException("AcademicYearId Not found");
            }

            var StudentListByAcademicYearQuery = _context.Students
                .Include(s => s.Class)
                .Include(s => s.Division)
                .Where(s => s.AcademicYearId == academicYearId);

            if (requestDTO.ClassId != null && requestDTO.ClassId > 0)
            {
                StudentListByAcademicYearQuery = StudentListByAcademicYearQuery.Where(s => s.ClassId == requestDTO.ClassId);
            }

            if (requestDTO.DivisionId != null && requestDTO.DivisionId > 0)
            {
                StudentListByAcademicYearQuery = StudentListByAcademicYearQuery.Where(s => s.DivisionId == requestDTO.DivisionId);
            }

            var studentList = await StudentListByAcademicYearQuery
                .Select(s => new GetStudentListByAcademicYearResponseDTO
                {
                    Name = s.FirstName + " " + s.MiddelName + " " + s.LastName,
                    Number = s.AdmissionNumber,
                    Class = s.Class == null ? null : s.Class.Name,
                    Division = s.Division == null ? null : s.Division.Name,
                    StudentId = s.StudentId
                })
                .ToListAsync();

            return studentList;
        }

        public async Task<GetStudentDetailsByAcademicYearResponseDTO> GetStudentDetailsByAcademicYearAsync(int academicYearId, int studentId)
        {
            var academicYear = await _context.AcademicYear.FirstOrDefaultAsync(c => c.AcademicYearId == academicYearId);
            if (academicYear == null)
            {
                throw new KeyNotFoundException("AcademicYearId Not found");
            }

            var student = await _context.Students.FirstOrDefaultAsync(c => c.StudentId == studentId);
            if (student == null)
            {
                throw new KeyNotFoundException("StudentId not found");
            }

            var studentDetails = await _context.Students
                .Include(s => s.Class)
                .Include(s => s.Division)
                .Where(s => s.AcademicYearId == academicYearId && s.StudentId == studentId)
                .Select(s => new GetStudentDetailsByAcademicYearResponseDTO
                {
                    Name = s.FirstName + " " + s.MiddelName + " " + s.LastName,
                    ClassId = s.ClassId,
                    Class = s.Class == null ? null : s.Class.Name,
                    DivisionId = s.DivisionId,
                    Division = s.Division == null ? null : s.Division.Name,
                    AdmissionNumber = s.AdmissionNumber,
                    RollNumber = s.RollNo == null ? 0 : s.RollNo.Value,
                    DateOfBirth = s.dob,
                    Gender = s.Gender.ToString(),
                    Address = s.Address,
                    EmailId = s.Email,
                    PhoneNumber = s.Mobile,
                    SchoolId = s.SchoolId
                })
                .FirstOrDefaultAsync();

            if (studentDetails == null)
            {
                throw new KeyNotFoundException("StudentId not found for this academic year");
            }

            var assignTeacher = await _context.Assignteachers
                .Include(a => a.teacher)
                .Where(a => a.class_id == studentDetails.ClassId && a.div_id == studentDetails.DivisionId)
                .Select(a => new Teacher
                {
                    FirstName = a.teacher.FirstName,
                    MiddleName = a.teacher.MiddleName,
                    LastName = a.teacher.LastName
                })
                .FirstOrDefaultAsync();

            if (assignTeacher != null)
            {
                studentDetails.ClassTeacher = assignTeacher.FirstName + " " + assignTeacher.MiddleName + " " + assignTeacher.LastName;
            }

            studentDetails.AwardsAndAchievements = await _context.studentachievement
                .Where(s => s.academicyearId == academicYearId && s.students_id == studentId)
                .Select(s => new AwardsAndAchievementDto
                {
                    Title = s.achievementName,
                    Date = s.achievementdate
                })
                .ToListAsync();

            studentDetails.AcademicPerformances = await _context.examtimetables
            .Include(et => et.examsubjects)
            .Where(et => et.schoolId == studentDetails.SchoolId)
            .Select(et => new AcademicPerformanceDto
            {
                Exam = et.ExamName,
                Date = et.examsubjects.Any() ?
                       et.examsubjects.Min(et => et.ExamDate) : null
                // ToDo -> Marks

            })
            .ToListAsync();

            //payment details are pending

            return studentDetails;
        }
        public async Task<List<StudentPromotionHistoryDTO>> GetStudentsByPreviousClassAsync(PromotionFilterDTO filter)
        {
            var query = _context.promotion
                .Include(p => p.student)
                .Where(p =>
                    p.fromAcademicyear == filter.AcademicYear &&
                    p.fromClassId == filter.ClassId)
                .AsQueryable();

            if (filter.DivisionId.HasValue && filter.DivisionId.Value > 0)
                query = query.Where(p => p.fromDivisionId == filter.DivisionId);

            if (!string.IsNullOrWhiteSpace(filter.StudentName))
            {
                var name = filter.StudentName.ToLower();
                query = query.Where(p =>
      ((
          (p.student.FirstName ?? "") + " " +
          ((p.student.MiddelName != null && p.student.MiddelName != "") ? p.student.MiddelName + " " : "") +
          (p.student.LastName ?? "")).Trim().ToLower().Contains(name)));

            }
            var classLookup = await _context.Classes
    .ToDictionaryAsync(c => c.ClassId, c => c.Name);

            // Lookup for division names
            var divisionLookup = await _context.Divisions
                .ToDictionaryAsync(d => d.DivisionId, d => d.Name);


            var result = await query
                .Select(p => new StudentPromotionHistoryDTO
                {
                    StudentId = p.student.StudentId,
                    Name = p.student.FirstName + " " +
                   (string.IsNullOrEmpty(p.student.MiddelName) ? "" : p.student.MiddelName + " ") +
                   p.student.LastName,
                    RollNo = p.student.RollNo,
                    classid = p.fromClassId ?? 0,
                    ClassName = (p.fromClassId != null && classLookup.ContainsKey(p.fromClassId.Value))
                ? classLookup[p.fromClassId.Value]
                : "",
                    divisionid = p.fromDivisionId,
                    DivisionName = (p.fromDivisionId != null && divisionLookup.ContainsKey(p.fromDivisionId.Value))
                ? divisionLookup[p.fromDivisionId.Value]
                : "",
                    AcademicYear = p.fromAcademicyear ?? 0
                })
                .ToListAsync();

            return result;
        }
        public async Task<StudentDetailsDTO?> GetStudentDetailsAsync(int studentId, int academicYearId)
        {
            var student = await _context.Students
                .Include(s => s.Class)
                .Include(s => s.Division).Include(s=>s.ParentStudents).ThenInclude(ps => ps.Parent)
                .FirstOrDefaultAsync(s => s.StudentId == studentId && s.AcademicYearId == academicYearId);

            if (student != null)
            {
                return new StudentDetailsDTO
                {
                    FullName = $"{student.FirstName} {student.MiddelName ?? ""} {student.LastName}".Trim(),
                    AdmissionPrefix = student.AdmissionPrefix ?? "NULL",
                    Admissionnumber = student.AdmissionNumber ?? "NULL",
                    ClassName = student.Class?.Name,
                    DivisionName = student.Division?.Name,
                    Gender = student.Gender,
                    DateOfBirth = student.dob,
                    Address = student.Address,
                    //city=student.City,
                    //state=student.State,
                    pincode=student.PinCode,
                    Mobile = student.ParentStudents?
                .Select(ps => ps.Parent?.PhoneNumber)
                .FirstOrDefault(p => !string.IsNullOrEmpty(p)),
                    Email =student.Email,
                    ProfileImageName= student.ProfileImageName

                };
            }

            var promotion = await _context.promotion
                .Include(p => p.student)
                .FirstOrDefaultAsync(p => p.studentId == studentId && p.fromAcademicyear == academicYearId);

            if (promotion?.student != null)
            {
                var fromClass = await _context.Classes.FirstOrDefaultAsync(c => c.ClassId == promotion.fromClassId);
                var fromDivision = await _context.Divisions.FirstOrDefaultAsync(d => d.DivisionId == promotion.fromDivisionId);

                var s = promotion.student;
                await _context.Entry(s)
    .Collection(st => st.ParentStudents)
    .Query()
    .Include(ps => ps.Parent)
    .LoadAsync(); 


                return new StudentDetailsDTO
                {
                    FullName = $"{s.FirstName} {s.MiddelName ?? ""} {s.LastName}".Trim(),
                    AdmissionPrefix = s.AdmissionPrefix ?? "NULL",
                    Admissionnumber = s.AdmissionNumber ?? "NULL",
                    ClassName = fromClass?.Name,
                    DivisionName = fromDivision?.Name,
                    Gender = s.Gender,
                    DateOfBirth = s.dob,
                    Address = s.Address,
                    //city = s.City,
                    //state = s.State,
                    pincode = s.PinCode,
                    Mobile = s.ParentStudents?
                .Select(ps => ps.Parent?.PhoneNumber)
                .FirstOrDefault(p => !string.IsNullOrEmpty(p)),
                    Email = s.Email,
                    ProfileImageName = s.ProfileImageName
                };
            }

            return null;
        }

        public async Task<List<StudentFeePaymentDTO>> GetStudentFeePaymentsAsync(int studentId, int academicYearId)
        {
            return await _context.StudentFeeTransactions
                .Where(sft => sft.StudentId == studentId && sft.AssignFee.AcademicYearId == academicYearId)
                .Select(sft => new StudentFeePaymentDTO
                {
                    FeeName = sft.AssignFee.OtherFeeName ?? sft.AssignFee.FeeType.FeeName,
                    DueDate = sft.DueDate,
                    AssignedAmount = sft.AssignedAmount,
                    PaidAmount = sft.PaidAmount,
                    PendingAmount = sft.PendingAmount,
                    Status = sft.Status
                })
                .ToListAsync();
        }
    }


}



