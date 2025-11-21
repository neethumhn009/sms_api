using Microsoft.AspNetCore.Identity;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Core.Types;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.BoardingHistoryDTO;
using SMSystem.Entity.ModelDTO.Homwork;
using SMSystem.Entity.ModelDTO.TeacherSubjectDto;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.pushnotificationservices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SMSystem.Services.Repository
{

    public class HomeworkRepository : IHomework
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Applicationuser> _userManager;
        private readonly StudentInterface _student;
        private readonly SubjectInterface _subject;
        private readonly ITeacherSubjectMapper _teacherSubjectMapper;
        private readonly PushNotificationService _pushservice;
        private readonly NotificationService _notificationService;
        private readonly Handlenotificationservices _commonNotificationService;
        public HomeworkRepository(ApplicationDbContext context, UserManager<Applicationuser> userManager, StudentInterface student, SubjectInterface subject, ITeacherSubjectMapper teacherSubjectMapper, PushNotificationService pushservice,NotificationService notificationService, Handlenotificationservices commonNotificationService)
        {
            this._context = context;
            _userManager = userManager;
            _student = student;
            _subject = subject;
            _teacherSubjectMapper = teacherSubjectMapper;
            _pushservice = pushservice;
            _notificationService = notificationService;
            _commonNotificationService = commonNotificationService;
        }
        public async Task<Homework> CreateHomeworkAsync(Homework _homework, string teacherId)
        {

            if (string.IsNullOrWhiteSpace(teacherId) || _homework.SubjectId == null)
            {
                throw new KeyNotFoundException("Teacher ID or Subject ID cannot be null or empty.");
            }
            // ✅ Check if the subject belongs to the class
            bool isSubjectInClass = await _context.TeacherAllocations
                .AnyAsync(cs => cs.ClassId == _homework.classId && cs.SubjectId == _homework.SubjectId);

            if (!isSubjectInClass)
            {
                throw new KeyNotFoundException($"Subject  is not assigned to this Class  .");
            }

            // ✅ Check if the teacher is assigned to the class
            bool isTeacherAssigned = await _context.TeacherAllocations
                .AnyAsync(at => at.ClassId == _homework.classId && at.DivisionId == _homework.DivisionId && at.TeacherId == teacherId);

            if (!isTeacherAssigned)
            {
                throw new InvalidOperationException($"Teacher ID {teacherId} is not assigned to Class ID {_homework.classId}.");
            }
            //var teacherSubjects = await GetSubjectsByTeacherIdAsync(teacherId);

            //if (!teacherSubjects.Any(ts => ts == _homework.SubjectId))
            //{
            //    throw new KeyNotFoundException($"Subject ID {_homework.SubjectId} is not valid for Teacher ID {teacherId}.");
            //}


            await _context.Homework.AddAsync(_homework);
            await _context.SaveChangesAsync();


            var homework = await _context.Homework
                .Include(h => h.Class)
                .Include(h => h.Division)
                .Include(h => h.Subject)
                .Include(h => h.Teacher)
                .FirstOrDefaultAsync(h => h.HomeworkId == _homework.HomeworkId);
            var rawClassName = homework.Class?.Name ?? "Class";
            bool isNumericClass = int.TryParse(rawClassName, out int numericClassVal);
            string classNameFormatted = isNumericClass ? $"Class {rawClassName}" : rawClassName;

            string divisionName = homework.Division?.Name ?? "Division";
            string subjectName = homework.Subject?.Name ?? "Subject";

            string title = "New Homework Assigned";
            string message = $"A new homework has been assigned for {classNameFormatted} {divisionName} in {subjectName}.";

            // 1️ Parent IDs (your common handler needs this)
            var parentUserIds = await _context.Students
                .Where(s =>
                    s.ClassId == _homework.classId &&
                    s.DivisionId == _homework.DivisionId &&
                    s.AcademicYearId == _homework.academicyearId &&
                    !s.IsDeleted)
                .SelectMany(s => s.ParentStudents
                    .Where(ps => ps.Parent.isParentLoginRequired == true)
                    .Select(ps => ps.ParentId))
                .Distinct()
                .ToListAsync();

            // 2 Teacher list → Only sender → so pass empty
            var teacherUserIds = new List<string>();

            // 3️ SuperAdmin list → not required here, pass empty
            var superAdminIds = new List<string>();
            if (_homework.schoolId == null)
                throw new Exception("School ID cannot be null for homework.");

            // 4 NOW CALL COMMON NOTIFICATION SERVICE
            await _commonNotificationService.HandleNotificationsAsync(
                _homework.schoolId.Value,          // school
                "Homework Assigned",         //  Must match Notificationcontrol.NotificationName
                title,                       // notification title
                message,                     // message body
                teacherUserIds,              // Teachers (none for homework)
                parentUserIds,               // Parents
                superAdminIds                // SuperAdmins (none)
            );

            return homework;

            }
        

        public async Task<List<int>> GetSubjectsByTeacherIdAsync(string teacherId)
        {

            if (string.IsNullOrWhiteSpace(teacherId))
            {
                throw new ArgumentException("Teacher ID cannot be null or empty", nameof(teacherId));
            }

            // Fetch subject IDs associated with the teacher
            var subjectIds = await _context.TeacherSubjects
                .Where(ts => ts.TeacherId.ToLower() == teacherId.ToLower())
                .Select(ts => ts.Subject.SubjectId) // Make sure Subject exists to access SubjectId
                .ToListAsync();

            return subjectIds; // Return the list of subject IDs
        }

        public async Task<Homework?> DeleteHomeworkAsync(int id)
        {

            var homework = await _context.Homework.FindAsync(id);
            if (homework == null) return null;
            _context.Homework.Remove(homework);
            await _context.SaveChangesAsync();
            return homework;
        }
        public async Task<bool> DeleteHomeworkCorrectionAsync(int id)
        {
            var homeworkCorrection = await _context.HomeworkCorrections.FindAsync(id);
            if (homeworkCorrection == null)
            {
                return false;
            }
            _context.HomeworkCorrections.Remove(homeworkCorrection);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }
        public async Task<List<GetHomeworkDTO>> GetAllAsync(int schoolId,int academicyearId)
        {
            var homeworks = await _context.Homework
           .Include(h => h.Class)
           .Include(h => h.Division)
           .Include(h => h.Subject)
           .Include(h => h.Teacher).Where(h=> h.schoolId == schoolId &&
            h.academicyearId == academicyearId )
           .Select(h => new GetHomeworkDTO
           {
               HomeworkId = h.HomeworkId,
               schoolId=h.schoolId,
               academicyearId=h.academicyearId,
               ClassId = h.Class.ClassId,
               DivisionId = h.Division.DivisionId,
               SubjectId = h.Subject.SubjectId,
               DescriptionText = h.DescriptionText,
               DescriptionFileName = h.DescriptionFileName,
               TeacherId = h.TeacherId,
               DueDate = h.DueDate,
               TeacherName = $"{h.Teacher.FirstName} {h.Teacher.MiddleName} {h.Teacher.LastName}".Trim(),
               SubjectName = h.Subject.Name,
               AcademicyearName=$"{h.AcademicYear.StartDate}-{h.AcademicYear.EndDate}",
               ClassName = h.Class.Name,
               DivisionName = h.Division.Name

           })
           .ToListAsync();
            return homeworks;

        }


        public async Task<List<StudentHomeworkDTO>> GetStudentHomeworksForParentAsync(int studentId)
        {
            var student = await _context.Students
                .Where(s => s.StudentId == studentId)
                .Select(s => new
                {
                    s.ClassId,
                    s.DivisionId,
                    s.FirstName,
                    s.MiddelName,
                    s.LastName,
                    s.RollNo
                })
                .FirstOrDefaultAsync();

            if (student == null)
            {
                throw new Exception("Student not found");
            }

            var homeworks = await _context.Homework
                .Include(h => h.Teacher)
                .Include(h => h.Subject)
                .Include(h => h.Class)
                .Include(h => h.Division)
                .Include(h => h.HomeworkCorrection)
                .Where(h => h.classId == student.ClassId && h.DivisionId == student.DivisionId)
                .ToListAsync();

            var studentHomeworks = homeworks.Select(homework => new StudentHomeworkDTO
            {
                HomeworkId = homework.HomeworkId,
                StudentId = studentId,
                RollNo = student.RollNo,
                StudentName = $"{student.FirstName} {student.MiddelName} {student.LastName}".Trim(),
                TeacherId = homework.TeacherId,
                TeacherName = $"{homework.Teacher?.FirstName ?? "Unknown"} {homework.Teacher?.MiddleName ?? string.Empty} {homework.Teacher?.LastName ?? "Unknown"}".Trim(),
                SubjectId = homework.SubjectId,
                SubjectName = homework.Subject?.Name ?? "Unknown",
                classId = homework.classId,
                ClassName = homework.Class?.Name ?? "Unknown",
                DivisionId = homework.DivisionId,
                DivisionName = homework.Division?.Name ?? "Unknown",
                DueDate = homework.DueDate,
                DescriptionText = homework.DescriptionText,
                DescriptionFileName = homework.DescriptionFileName,
                Status = homework.HomeworkCorrection?.FirstOrDefault()?.Status ?? HWStatusEnum.Pending
            }).ToList();

            return studentHomeworks;
        }

        public async Task<List<GetHomeworkDTO>> GetAllAsyncByTeacherId(string teacherId, int classId, int divisionId,int academicyearId)
        {
            // Validate the teacherId parameter
            if (string.IsNullOrWhiteSpace(teacherId))
            {
                return new List<GetHomeworkDTO>();
            }
            
            // Verify if the teacherId is valid
            var teacher = await _userManager.FindByIdAsync(teacherId);
            if (teacher == null)
            {
                return new List<GetHomeworkDTO>();
            }
            var academicYearExists = await _context.AcademicYear.AnyAsync(a => a.AcademicYearId == academicyearId);
            if (!academicYearExists)
            {
                return new List<GetHomeworkDTO>();
            }

            // Fetch all homeworks for the specified teacherId
            var homeworksQuery = _context.Homework
                .Include(h => h.Class)
                .Include(h => h.Division)
                .Include(h => h.Subject)
                .Include(h => h.Teacher)
                .Where(h => h.TeacherId == teacherId &&h.academicyearId == academicyearId );


            if (classId > 0)
            {
                homeworksQuery = homeworksQuery.Where(h => h.classId == classId);
            }

            if (divisionId > 0)
            {
                homeworksQuery = homeworksQuery.Where(h => h.DivisionId == divisionId);
            }


            var homeworks = await homeworksQuery
                .Select(h => h.ToGetHomework())
                .ToListAsync();

            return homeworks;
        }

        public async Task<List<GetHomeworkDTO>> GetAllActiveHomeworksAsyncByTeacherId(string teacherId, int classId, int divisionId, int subjectId)
        {
            // Validate the teacherId parameter
            if (string.IsNullOrWhiteSpace(teacherId))
            {
                return new List<GetHomeworkDTO>();
            }

            // Verify if the teacherId is valid
            var teacher = await _userManager.FindByIdAsync(teacherId);
            if (teacher == null)
            {
                return new List<GetHomeworkDTO>();
            }

            // Fetch all homeworks for the specified teacherId
            var homeworksQuery = _context.Homework
                .Include(h => h.Class)
                .Include(h => h.Division)
                .Include(h => h.Subject)
                .Include(h => h.Teacher)
                .Where(h => h.TeacherId == teacherId);

            // Convert the query to a list first, then apply filtering in memory to avoid DB translation issues
            var homeworksList = await homeworksQuery.ToListAsync();

            // Filter out homeworks with a due date greater than the current UTC date
            var activeHomeworks = homeworksList
                .Where(h => h.DueDate.ToDateTime(new TimeOnly(0, 0)) > DateTime.UtcNow)
                .AsQueryable();

            // Filter by classId if provided
            if (classId > 0)
            {
                activeHomeworks = activeHomeworks.Where(h => h.classId == classId);
            }

            // Filter by divisionId if provided
            if (divisionId > 0)
            {
                activeHomeworks = activeHomeworks.Where(h => h.DivisionId == divisionId);
            }

            // Filter by subjectId if provided
            if (subjectId > 0)
            {
                activeHomeworks = activeHomeworks.Where(h => h.SubjectId == subjectId);
            }

            // Execute the query and select into DTOs
            var homeworks = activeHomeworks
                .Select(h => h.ToGetHomework())
                .ToList(); // Call ToList after all filtering to execute in-memory

            return homeworks;
        }

        public async Task<List<GetHomeworkDTO>> GetAllOverdueHomeworksAsyncByTeacherId(string teacherId, int classId, int divisionId, int subjectId,int academicyearId)
        {
            // Validate the teacherId parameter
            if (string.IsNullOrWhiteSpace(teacherId))
            {
                return new List<GetHomeworkDTO>();
            }

            // Verify if the teacherId is valid
            var teacher = await _userManager.FindByIdAsync(teacherId);
            if (teacher == null)
            {
                return new List<GetHomeworkDTO>();
            }

            // Fetch all homeworks for the specified teacherId
            var homeworksQuery = _context.Homework
                .Include(h => h.Class)
                .Include(h => h.Division)
                .Include(h => h.Subject)
                .Include(h => h.Teacher)
                .Where(h => h.TeacherId == teacherId&& h.academicyearId == academicyearId );

            // Convert the query to a list first to avoid DB translation issues
            var homeworksList = await homeworksQuery.ToListAsync();

            // Get the current UTC date
            // Get the current date as DateOnly
            var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);

            // Filter out homeworks with a due date less than the current date
            var overdueHomeworks = homeworksList
                .Where(h => h.DueDate < currentDate) // This works now since both are of type DateOnly.
                .AsQueryable();


            // Filter by classId if provided
            if (classId > 0)
            {
                overdueHomeworks = overdueHomeworks.Where(h => h.classId == classId);
            }

            // Filter by divisionId if provided
            if (divisionId > 0)
            {
                overdueHomeworks = overdueHomeworks.Where(h => h.DivisionId == divisionId);
            }

            // Filter by subjectId if provided
            if (subjectId > 0)
            {
                overdueHomeworks = overdueHomeworks.Where(h => h.SubjectId == subjectId);
            }

            // Execute the query and select into DTOs
            var homeworks = overdueHomeworks
                .Select(h => h.ToGetHomework())
                .ToList(); // Call ToList after all filtering to execute in-memory

            return homeworks;
        }


        public async Task<List<GetHomeworkDTO>> GetHomeworkAsyncByTeacherIdByHomeworkId(string teacherId, int classId, int divisionId, int homeworkId)
        {
            // Validate the teacherId parameter
            if (string.IsNullOrWhiteSpace(teacherId))
            {
                return new List<GetHomeworkDTO>();
            }

            // Verify if the teacherId is valid
            var teacher = await _userManager.FindByIdAsync(teacherId);
            if (teacher == null)
            {
                return new List<GetHomeworkDTO>();
            }

            // Begin constructing the query
            var homeworksQuery = _context.Homework
                .Include(h => h.Class)
                .Include(h => h.Division)
                .Include(h => h.Subject)
                .Include(h => h.Teacher)
                .Where(h => h.TeacherId == teacherId);

            // Filter by classId if provided and valid
            if (classId > 0)
            {
                homeworksQuery = homeworksQuery.Where(h => h.classId == classId);
            }

            // Filter by divisionId if provided and valid
            if (divisionId > 0)
            {
                homeworksQuery = homeworksQuery.Where(h => h.DivisionId == divisionId);
            }

            // Filter by homeworkId if provided
            if (homeworkId > 0)
            {
                homeworksQuery = homeworksQuery.Where(h => h.HomeworkId == homeworkId);
            }

            // Execute the query and return the results
            var homeworks = await homeworksQuery
                .Select(h => h.ToGetHomework())
                .ToListAsync()
                .ConfigureAwait(false);

            return homeworks;
        }
        public async Task<List<StudentHomeworkDTO>> GetAllStudentsHomeworkByTeacherIdByHomeworkIdAsync(string teacherId, int classId, int divisionId, int homeworkId)
        {
            // Fetch homework, ensuring to include relevant navigation properties.
            var homework = await _context.Homework
                .Include(h => h.Class)
                .Include(h => h.Division)
                .Include(h => h.Subject)
                .Include(h => h.Teacher)
                .FirstOrDefaultAsync(h => h.HomeworkId == homeworkId
                                          && h.TeacherId == teacherId
                                          && h.classId == classId
                                          && h.DivisionId == divisionId);

            // Check if homework exists
            if (homework == null)
            {
                return new List<StudentHomeworkDTO>();
            }

            // Initialize the list to hold StudentHomeworkDTO objects
            var studentHomeworks = new List<StudentHomeworkDTO>();
            var students = await _student.GetStudentsByClassAndDivisionAsync(classId, divisionId);

            // Loop through the students related to the homework
            foreach (var student in students)
            {
                // Create a new DTO for each student
                StudentHomeworkDTO dto = new StudentHomeworkDTO
                {
                    HomeworkId = homework.HomeworkId,
                    StudentId = student.StudentId,
                    RollNo = student.RollNumber,
                    StudentName = $"{student.FirstName} {student.LastName}".Trim(),
                    TeacherId = homework.TeacherId,
                    TeacherName = homework.Teacher != null
                        ? $"{homework.Teacher.FirstName} {homework.Teacher.MiddleName} {homework.Teacher.LastName}".Trim()
                        : "Unknown",
                    SubjectId = homework.SubjectId,
                    SubjectName = homework.Subject?.Name ?? "Unknown",
                    classId = homework.classId,
                    ClassName = homework.Class?.Name ?? "Unknown",
                    DivisionId = homework.DivisionId,
                    DivisionName = homework.Division?.Name ?? "Unknown",
                    DueDate = homework.DueDate,
                    DescriptionText = homework.DescriptionText,
                    DescriptionFileName = homework.DescriptionFileName,
                    Status = 0
                };

                // Add the DTO to the list
                studentHomeworks.Add(dto);
            }

            return studentHomeworks; // Return the populated list
        }



        public async Task<List<GetHomeworkCorrectionDTO>> GetAllHomeworkCorrectionsAsync(int schoolId,int academicyearId)
        {
            var homeworkCorrections = await _context.HomeworkCorrections
                .Include(h => h.Student)
                .Include(h => h.Teacher)
                .Include(h => h.Homework)
                    .ThenInclude(hw => hw.Subject)
                .Include(h => h.Homework.Class) // Ensure the Class is included for class name
                .Include(h => h.Homework.Division).Where(h=>h.Homework.schoolId==schoolId&&h.Homework.academicyearId==academicyearId) // Ensure the Division is included for division name
                .ToListAsync();

            // Map each HomeworkCorrection to GetHomeworkCorrectionDTO
            var result = homeworkCorrections.Select(h => HomeworkMapper.ToGetHomeworkCorrection(h)).ToList();

            return result;
        }


        public async Task<Homework?> GetHomeworkByIdAsync(int id)
        {

            return await _context.Homework

                .Include(a => a.Class)
                .Include(a => a.Division)
                .Include(a => a.Subject)
                .Include(a => a.Teacher)
                .FirstOrDefaultAsync(s => s.HomeworkId == id);
        }

        public async Task<List<GetHomeworkCorrectionDTO>> GetAllUploadHomeworksByTeacherIdAsync(string teacherId, int classId, int divisionId, int homeworkId)
        {
            // Prepare the base query
            var homeworkCorrectionsQuery = _context.HomeworkCorrections
                .Include(h => h.Student)
                .Include(h => h.Homework.Subject)
                .Include(h => h.Homework.Teacher)
                .Include(h => h.Homework.Class)
                .Include(h => h.Homework.Division)
                .Where(h =>
                    _context.Homework
                        .Where(hw => hw.TeacherId == teacherId && hw.classId == classId && hw.DivisionId == divisionId)
                        .Select(hw => hw.HomeworkId)
                        .Contains(h.HomeworkId) &&
                    (h.TeacherId == teacherId || h.TeacherId == null) &&
                    h.HomeworkId == homeworkId // Filter by compulsory homeworkId
                );

            // Execute the query
            var homeworkCorrections = await homeworkCorrectionsQuery.ToListAsync();

            // Check if there are any corrections available
            if (!homeworkCorrections.Any())
            {
                throw new InvalidOperationException("No homework corrections found for the specified criteria.");
            }

            // Map the retrieved corrections to DTOs
            var result = homeworkCorrections.Select(h => h.ToGetHomeworkCorrection()).ToList();

            return result;
        }


        public async Task<List<GetHomeworkCorrectionDTO>> GetUploadHomeworksByStudentByTeacherIdAsync(
        string teacherId,
        int classId,
        int divisionId,
        int homeworkId)
        {
            // Retrieve homework corrections with necessary includes and filters
            var homeworkCorrections = await _context.HomeworkCorrections
                .Include(h => h.Student)
                .Include(h => h.Homework.Subject)
                .Include(h => h.Homework.Teacher)
                .Include(h => h.Homework.Class) // Include Class here
                .Include(h => h.Homework.Division) // Include Division here
                .Where(h =>
                    h.HomeworkId == homeworkId &&
                    h.Homework.TeacherId == teacherId &&
                    h.Status < HWStatusEnum.Submitted)
                .ToListAsync()
                .ConfigureAwait(false);

            // Check if there are any corrections available
            if (!homeworkCorrections.Any())
            {
                throw new InvalidOperationException("No homework corrections found for the specified teacher and homework ID.");
            }

            // Map the retrieved corrections to DTOs using the extension method
            var result = homeworkCorrections.Select(h => h.ToGetHomeworkCorrection()).ToList();

            return result;
        }

        public async Task<List<GetHomeworkCorrectionDTO>> GetUploadHomeworksCorrectedByTeacherIdAsync(
      string teacherId,
      int classId,
      int divisionId,
      int homeworkId)
        {
            // Retrieve homework corrections with necessary includes and filters
            var homeworkCorrections = await _context.HomeworkCorrections
                .Include(h => h.Student)
                .Include(h => h.Homework.Subject)
                .Include(h => h.Homework.Teacher)
                .Include(h => h.Homework.Class) // Include Class here
                .Include(h => h.Homework.Division) // Include Division here
                .Where(h =>
                    h.HomeworkId == homeworkId &&
                    h.Homework.TeacherId == teacherId &&
                    h.Status > HWStatusEnum.Submitted
                    )
                .ToListAsync()
                .ConfigureAwait(false);

            // Check if there are any corrections available
            if (!homeworkCorrections.Any())
            {
                throw new InvalidOperationException("No homework corrections found for the specified teacher and homework ID.");
            }

            // Map the retrieved corrections to DTOs using the extension method
            var result = homeworkCorrections.Select(h => h.ToGetHomeworkCorrection()).ToList();

            return result;
        }



        public async Task<IEnumerable<NotSubmittedStudnetsDTO>> GetStudentsNotSubmittingHomeworkAsync(string teacherId, int classId, int divisionId, int homeworkId)
        {
            // Get submitted student IDs
            var submittedStudentIds = await _context.HomeworkCorrections
                .Where(hw => hw.HomeworkId == homeworkId && hw.TeacherId == teacherId)
                .Select(hw => hw.StudentId)
                .Where(id => id.HasValue)
                .Select(id => id.Value)
                .ToListAsync()
                .ConfigureAwait(false);

            // Get all student IDs in the specified class and division
            var allStudentIds = await _context.Students
                .Where(s => s.ClassId == classId && s.DivisionId == divisionId)
                .Select(s => s.StudentId)
                .ToListAsync()
                .ConfigureAwait(false);

            // Identify students who have not submitted their homework
            var nonSubmittersIds = allStudentIds.Except(submittedStudentIds).ToList();

            // Get homework details
            var homeworkDetails = await _context.Homework
                .Where(hw => hw.HomeworkId == homeworkId)
                .Select(hw => new
                {
                    hw.SubjectId,
                    hw.DueDate,
                    hw.DescriptionText,
                    hw.DescriptionFileName
                })
                .FirstOrDefaultAsync()
                .ConfigureAwait(false);
            // Use GroupBy to handle potential duplicates in HomeworkCorrections
            var homeworkCorrectionLookup = await _context.HomeworkCorrections
                .Where(hw => hw.HomeworkId == homeworkId)
                .GroupBy(hw => hw.StudentId)
                .Select(g => new
                {
                    StudentId = g.Key,
                    Status = g.OrderByDescending(hw => hw.SubmittedAt).FirstOrDefault().Status // Assuming CreatedAt is available
                })
                // Filter out any entries where StudentId is null
                .Where(g => g.StudentId.HasValue)
                .ToDictionaryAsync(g => g.StudentId.Value, g => g.Status);


            // Fetch students who haven't submitted the homework along with class and division details
            var nonSubmitters = await _context.Students
                .Where(s => nonSubmittersIds.Contains(s.StudentId))
                .Select(s => new
                {
                    s.StudentId,
                    s.RollNo,
                    StudentName = $"{s.FirstName} {s.MiddelName} {s.LastName}".Trim(),
                    s.ClassId,
                    s.DivisionId,
                    ClassName = s.Class.Name,
                    DivisionName = s.Division.Name
                })
                .ToListAsync()
                .ConfigureAwait(false);

            // Create DTOs for students with ToDo or Pending status
            var result = nonSubmitters
                .Select(s =>
                {
                    var status = homeworkCorrectionLookup.TryGetValue(s.StudentId, out var correctionStatus)
                        ? correctionStatus
                        : HWStatusEnum.Pending;

                    if (status == HWStatusEnum.Pending || status == HWStatusEnum.Pending)
                    {
                        var subjectId = homeworkDetails?.SubjectId ?? 0;
                        var subjectName = subjectId > 0
                            ? _context.Subject.FirstOrDefault(sub => sub.SubjectId == subjectId)?.Name ?? "Unknown"
                            : "Unknown";

                        return new NotSubmittedStudnetsDTO
                        {
                            StudentId = s.StudentId,
                            RollNo = s.RollNo,
                            StudentName = s.StudentName,
                            ClassId = s.ClassId,
                            DivisionId = s.DivisionId,
                            ClassName = s.ClassName,
                            DivisionName = s.DivisionName,
                            HomeworkId = homeworkId,
                            SubjectId = subjectId,
                            SubjectName = subjectName,
                            DescriptionText = homeworkDetails?.DescriptionText,
                            DescriptionFileName = homeworkDetails?.DescriptionFileName,
                            DueDate = homeworkDetails?.DueDate ?? DateOnly.MinValue,
                            Status = status
                        };
                    }
                    return null;
                })
                .Where(dto => dto != null)
                .ToList();

            return result;
        }






        public async Task<HomeworkCorrection?> GetHomeworkCorrectionByIdAsync(int id)
        {
            return await _context.HomeworkCorrections
                 .Include(h => h.Student)
                 .Include(h => h.Homework)
                     .ThenInclude(hw => hw.Subject)
                 .Include(h => h.Homework.Teacher)
                 .FirstOrDefaultAsync(s => s.HWCorectionId == id);
        }

        public async Task<Homework?> UpdateHomeworkAsync(int id, Homework _homework)
        {
            var existingHomework = await _context.Homework.FindAsync(id);

            if (existingHomework == null) return null;

            // ✅ Update properties
            existingHomework.classId = _homework.classId;
            existingHomework.DivisionId = _homework.DivisionId;
            existingHomework.SubjectId = _homework.SubjectId;
            existingHomework.DescriptionText = _homework.DescriptionText;
            existingHomework.DueDate = _homework.DueDate;
            existingHomework.TeacherId = _homework.TeacherId;

            // ✅ Keep the old file if no new file is uploaded
            if (!string.IsNullOrEmpty(_homework.DescriptionFileName))
            {
                existingHomework.DescriptionFileName = _homework.DescriptionFileName;
            }

            await _context.SaveChangesAsync();

            var homework = await _context.Homework
                .Include(a => a.Class)
                .Include(a => a.Division)
                .Include(a => a.Subject)
                .Include(a => a.Teacher)
                .FirstOrDefaultAsync(s => s.HomeworkId == id);

            if (homework != null)
            {
                // ✅ Format class/subject
                var rawClassName = homework.Class?.Name ?? "Class";
                var isNumericClass = int.TryParse(rawClassName, out _);
                var formattedClassName = isNumericClass ? $"Class {rawClassName}" : rawClassName;
                var divisionName = homework.Division?.Name ?? "";
                var subjectName = homework.Subject?.Name ?? "Subject";

                var title = "Updated Homework";
                var message = $"The homework for {formattedClassName} {divisionName} in {subjectName} has been updated.";

                // ✅ Fetch notification control for "Homework Assigned"
                var notifControl = await _context.Notificationcontrols
                    .Include(n => n.NotificationChannels)
                    .FirstOrDefaultAsync(n =>
                        n.NotificationName.ToLower() == "homework assigned" &&
                        n.SchoolId == homework.schoolId &&
                        n.Enable == true);

                if (notifControl != null && notifControl.parentnotify == true)
                {
                    // ✅ Get allowed channels
                    var flatChannels = notifControl.Channelsnotification?
                        .ToLower()
                        .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                        ?? Array.Empty<string>();

                    var tableChannels = notifControl.NotificationChannels
                        .Where(nc => nc.UserType?.ToLower() == "parent")
                        .Select(nc => nc.NotificationChannelName.ToLower())
                        .ToList();

                    var allChannels = flatChannels.Union(tableChannels).Distinct().ToList();

                    bool sendPush = allChannels.Contains("pushnotification");
                    bool saveToDb = allChannels.Contains("notification");

                    // ✅ Get parent IDs
                    var parentIds = await _context.Students
                        .Where(s => s.ClassId == homework.classId &&
                                    s.DivisionId == homework.DivisionId &&
                                    s.AcademicYearId == homework.academicyearId &&
                                    !s.IsDeleted)
                        .SelectMany(s => s.ParentStudents
                            .Where(ps => ps.Parent.isParentLoginRequired == true)
                            .Select(ps => ps.ParentId))
                        .Distinct()
                        .ToListAsync();

                    if (saveToDb && parentIds.Any())
                    {
                        await _notificationService.SaveParentNotificationsAsync(
                            parentIds,
                            title,
                            message,
                            homework.TeacherId ?? "System"
                        );
                    }

                    if (sendPush && parentIds.Any())
                    {
                        var deviceIds = await _context.ParentDevices
                            .Where(d => parentIds.Contains(d.ParentId))
                            .Select(d => d.DeviceId)
                            .Where(id => !string.IsNullOrWhiteSpace(id))
                            .Distinct()
                            .ToListAsync();

                        if (deviceIds.Any())
                        {
                            await _pushservice.SendPushNotificationAsync(title, message, deviceIds);
                        }
                    }
                }
            }

            return homework;
        }

        public async Task<HomeworkCorrection?> UpdateHomeworkCorrectionAsync(HomeworkCorrection homeworkCorrection)
        {
            if (homeworkCorrection == null)
            {
                throw new ArgumentNullException(nameof(homeworkCorrection));
            }

            // Check if the homework correction exists based on HWCorrectionId
            int homeworkCorrectionId = homeworkCorrection.HWCorectionId;
            var existingHomeworkCorrection = await _context.HomeworkCorrections
                .FirstOrDefaultAsync(h => h.HWCorectionId == homeworkCorrectionId);

            // Check if the homework correction exists
            if (existingHomeworkCorrection == null)
            {
                return null;
            }

            // Check associated homework, including Class and Division
            var existingHomework = await _context.Homework
                .Include(hw => hw.Class)
                .Include(hw => hw.Division)
                .FirstOrDefaultAsync(hw => hw.HomeworkId == existingHomeworkCorrection.HomeworkId);

            // Ensure the associated homework exists
            if (existingHomework == null)
            {
                throw new Exception("Homework not found.");
            }

            // Update properties of the existing homework correction
            existingHomeworkCorrection.Status = homeworkCorrection.Status;
            existingHomeworkCorrection.Reviewstatus = homeworkCorrection.Reviewstatus;
            existingHomeworkCorrection.Remarks = homeworkCorrection.Remarks;

            // Check if the TeacherId is being updated
            if (homeworkCorrection.TeacherId != existingHomeworkCorrection.TeacherId)
            {
                existingHomeworkCorrection.TeacherId = homeworkCorrection.TeacherId; // Update TeacherId
            }

            // Save changes to the database
            await _context.SaveChangesAsync();

            // Retrieve the updated homework correction along with related data
            return await _context.HomeworkCorrections
                .Include(h => h.Student)
                .Include(h => h.Homework)
                    .ThenInclude(hw => hw.Subject)
                .Include(h => h.Homework.Teacher)
                .Include(h => h.Homework.Class)
                .Include(h => h.Homework.Division)
                .FirstOrDefaultAsync(h => h.HWCorectionId == existingHomeworkCorrection.HWCorectionId);
        }


        public async Task<TeacherHomeworkCorrectionStatusDTO> GetHomeworkCorrectionStatusUpdateAsync(string teacherId, int homeworkCorrectionId)
        {
            // Check if the IDs are valid
            if (homeworkCorrectionId <= 0)
            {
                throw new ArgumentException("Invalid homework correction ID.", nameof(homeworkCorrectionId));
            }

            // Validate teacherId as a string
            if (string.IsNullOrEmpty(teacherId))
            {
                throw new ArgumentException("Invalid teacher ID.", nameof(teacherId));
            }

            // Combine checks into one query for better readability
            var homeworkCorrection = await _context.HomeworkCorrections
                .Where(h => h.HWCorectionId == homeworkCorrectionId && h.TeacherId == teacherId && h.Status > HWStatusEnum.Submitted)
                .Select(h => new TeacherHomeworkCorrectionStatusDTO
                {
                    Remarks = h.Remarks,
                    Status = h.Status // Convert enum to string for the DTO
                })
                .FirstOrDefaultAsync();

            // Log the result
            if (homeworkCorrection == null)
            {
                // Log that no homework correction was found
                Console.WriteLine($"No homework correction found for Teacher ID: {teacherId}, Homework Correction ID: {homeworkCorrectionId}");
            }

            return homeworkCorrection;
        }




        //***************************************//STUDENT SIDE//********************************************* //

        //1-GETTING HOMEWORK BY STUDENT//
        public async Task<List<StudentHomeworkDTO>> GetStudentHomeworksAsync(int studentId, DateOnly? startDate = null, DateOnly? endDate = null)
        {
            // Fetch the student by ID
            var student = await _context.Students
                .Where(s => s.StudentId == studentId)
                .Select(s => new
                {
                    s.ClassId,
                    s.DivisionId,
                    s.FirstName,
                    s.MiddelName,
                    s.LastName,
                    s.RollNo
                })
                .FirstOrDefaultAsync();

            if (student == null)
            {
                throw new Exception("Student not found");
            }

            var query = _context.Homework
                .Include(h => h.Teacher)
                .Include(h => h.Subject)
                .Include(h => h.Class)
                .Include(h => h.Division)
                .Include(h => h.HomeworkCorrection)
                .Where(h => h.classId == student.ClassId && h.DivisionId == student.DivisionId)
                .AsQueryable();

            // Apply optional date range filter
            if (startDate.HasValue)
            {
                query = query.Where(h => h.DueDate >= startDate.Value);
            }
            if (endDate.HasValue)
            {
                query = query.Where(h => h.DueDate <= endDate.Value);
            }

            var homeworks = await query.ToListAsync();
            // Get current UTC time
            DateTime utcTime = DateTime.UtcNow;

            // Get the IST timezone info
            TimeZoneInfo indianTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            // Convert UTC time to IST
            //DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, indianTimeZone);


            var studentHomeworks = homeworks.Select(homework => new StudentHomeworkDTO
            {
                HomeworkId = homework.HomeworkId,
                academicyearId=homework.academicyearId,
                StudentId = studentId,
                RollNo = student.RollNo,
                StudentName = $"{student.FirstName} {student.MiddelName} {student.LastName}".Trim(),
                academicyearName = homework.AcademicYear != null
        ? $"{homework.AcademicYear.StartDate}-{homework.AcademicYear.EndDate}"
        : "N/A",
                TeacherId = homework.TeacherId,
                TeacherName = $"{homework.Teacher?.FirstName ?? "Unknown"} {homework.Teacher?.MiddleName ?? string.Empty} {homework.Teacher?.LastName ?? "Unknown"}".Trim(),
                SubjectId = homework.SubjectId,
                SubjectName = homework.Subject?.Name ?? "Unknown",
                SubjectTypeName = homework.Subject?.SubjectType.ToString() ?? "Unknown",
                classId = homework.classId,
                ClassName = homework.Class?.Name ?? "Unknown",
                DivisionId = homework.DivisionId,
                DivisionName = homework.Division?.Name ?? "Unknown",
                DueDate = homework.DueDate,
                //AssignedDate = homework.CreatedDate,
                AssignedDate = homework.CreatedDate.HasValue
    ? TimeZoneInfo.ConvertTime(
        homework.CreatedDate.Value,
        TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"))
    : (DateTime?)null,

                DescriptionText = homework.DescriptionText,
                DescriptionFileName = homework.DescriptionFileName,
                Status = homework.HomeworkCorrection
    ?.FirstOrDefault(c => c.StudentId == studentId)?.Status
    ?? HWStatusEnum.Pending,
                submitmode = homework.HomeworkCorrection?
        .FirstOrDefault(c => c.StudentId == studentId)?
        .submitmode
            }).ToList();


            return studentHomeworks;
        }
       

        public async Task<List<StudentHomeworkDTO>> GetStudentHomeworksBySubjectIdAsync(int studentId, int subjectId,int academicyearId)
        {
            // Fetch the student by ID
            var student = await _context.Students
                .Where(s => s.StudentId == studentId)
                .Select(s => new
                {
                    s.ClassId,
                    s.DivisionId,
                    s.FirstName,
                    s.MiddelName,
                    s.LastName,
                    s.RollNo
                })
                .FirstOrDefaultAsync();

            // Check if student exists
            if (student == null)
            {
                throw new Exception("Student not found");
            }

            // Retrieve the homeworks for the student's class and division filtering by subjectId
            var homeworks = await _context.Homework
                .Include(h => h.Teacher)
                .Include(h => h.Subject)
                .Include(h => h.Class)
                .Include(h => h.Division)
                .Include(h => h.AcademicYear)

                .Include(h => h.HomeworkCorrection).Include(h => h.AcademicYear)
                .Where(h => h.classId == student.ClassId
                             && h.DivisionId == student.DivisionId
                             && h.SubjectId == subjectId) // Added filtering by SubjectId
                .ToListAsync();

            // Map the homeworks to StudentHomeworkDTO
            var studentHomeworks = homeworks.Select(homework => new StudentHomeworkDTO
            {
                HomeworkId = homework.HomeworkId,
                academicyearId=homework.academicyearId,
                academicyearName=$"{homework.AcademicYear.StartDate}-{homework.AcademicYear.EndDate}",
                StudentId = studentId,
                RollNo = student.RollNo,
                StudentName = $"{student.FirstName} {student.MiddelName} {student.LastName}".Trim(),
                TeacherId = homework.TeacherId,
                TeacherName = $"{homework.Teacher?.FirstName ?? "Unknown"} {homework.Teacher?.MiddleName ?? string.Empty} {homework.Teacher?.LastName ?? "Unknown"}".Trim(),
                SubjectId = homework.SubjectId,
                SubjectName = homework.Subject?.Name ?? "Unknown",
                classId = homework.classId,
                ClassName = homework.Class?.Name ?? "Unknown",
                DivisionId = homework.DivisionId,
                DivisionName = homework.Division?.Name ?? "Unknown",
                DueDate = homework.DueDate,
                DescriptionText = homework.DescriptionText,
                DescriptionFileName = homework.DescriptionFileName,
                Status = homework.HomeworkCorrection?.FirstOrDefault()?.Status ?? HWStatusEnum.Pending // or your default status
            }).ToList();

            return studentHomeworks;
        }

        public async Task<List<StudentHomeworkDTO>> GetNotSubmittingStudentHomeworksBySubjectIdAsync(int studentId, int subjectId,int academicyearId)
        {
            // Fetch the student by ID
            var student = await _context.Students
                .Where(s => s.StudentId == studentId)
                .Select(s => new
                {
                    s.ClassId,
                    s.DivisionId,
                    s.FirstName,
                    s.MiddelName,
                    s.LastName,
                    s.RollNo
                })
                .FirstOrDefaultAsync();

            // Check if student exists
            if (student == null)
            {
                throw new Exception("Student not found");
            }

            // Retrieve the homeworks for the student's class and division filtering by subjectId
            var homeworks = await _context.Homework
                .Include(h => h.Teacher)
                .Include(h => h.Subject)
                .Include(h => h.Class)
                .Include(h => h.Division)
                .Include(h => h.HomeworkCorrection).Include(h => h.AcademicYear)
                .Where(h => h.classId == student.ClassId
                             && h.DivisionId == student.DivisionId
                             && h.SubjectId == subjectId&&h.academicyearId==academicyearId) // Added filtering by SubjectId
                .ToListAsync();

            // Filter homeworks by status (less than OnTimeSubmission)
            var filteredHomeworks = homeworks
                .Where(homework =>
                    (homework.HomeworkCorrection?.FirstOrDefault()?.Status ?? HWStatusEnum.Pending) < HWStatusEnum.Submitted
                )
                .ToList(); // ✅ Now correctly applied to the filtered collection


            // Map the filtered homeworks to StudentHomeworkDTO
            var studentHomeworks = homeworks.Select(homework => new StudentHomeworkDTO
            {
                HomeworkId = homework.HomeworkId,
                academicyearId = homework.academicyearId ?? 0,
                StudentId = studentId,
                RollNo = student.RollNo,
                StudentName = $"{student.FirstName} {student.MiddelName} {student.LastName}".Trim(),
                academicyearName = homework.AcademicYear != null
         ? $"{homework.AcademicYear.StartDate}-{homework.AcademicYear.EndDate}"
         : "N/A",
                TeacherId = homework.TeacherId,
                TeacherName = homework.Teacher != null
         ? $"{homework.Teacher.FirstName} {homework.Teacher.MiddleName} {homework.Teacher.LastName}".Trim()
         : "Unknown",
                SubjectId = homework.SubjectId,
                SubjectName = homework.Subject?.Name ?? "Unknown",
                classId = homework.classId,
                ClassName = homework.Class?.Name ?? "Unknown",
                DivisionId = homework.DivisionId,
                DivisionName = homework.Division?.Name ?? "Unknown",
                DueDate = homework.DueDate,
                AssignedDate = homework.CreatedDate,
                DescriptionText = homework.DescriptionText,
                DescriptionFileName = homework.DescriptionFileName,
                Status = homework.HomeworkCorrection?.FirstOrDefault()?.Status ?? HWStatusEnum.Pending
            }).ToList();

            return studentHomeworks;
        }



        // 2-UPLOAD HOMEWORK BY STUDENT//
        public async Task<HomeworkCorrection> CreateHomeworkUploadAsync(HomeworkCorrection homeworkCorrection)
        {
            var homework = await _context.Homework
                .FirstOrDefaultAsync(h => h.HomeworkId == homeworkCorrection.HomeworkId);

            if (homework == null)
                throw new Exception("Homework not found.");

            // Check submission date
            bool isSubmissionOnTime = homework.DueDate >= DateOnly.FromDateTime(homeworkCorrection.SubmittedAt);
            //if (!isSubmissionOnTime)
            //    throw new Exception("Cannot upload homework. The due date has already passed.");

            // Check student validity
            var student = await _context.Students
                .Where(s => s.StudentId == homeworkCorrection.StudentId)
                .Select(s => new { s.ClassId, s.DivisionId })
                .FirstOrDefaultAsync();

            if (student == null)
                throw new Exception("Student not found");

            if (homework.classId != student.ClassId || homework.DivisionId != student.DivisionId)
                throw new Exception("Student is not allowed to upload homework for this class/division.");

            // Assign subject ID
            homeworkCorrection.SubjectId = homework.SubjectId;

            // Check if a submission already exists
            var existingCorrection = await _context.HomeworkCorrections
                .FirstOrDefaultAsync(hc =>
                    hc.StudentId == homeworkCorrection.StudentId &&
                    hc.HomeworkId == homeworkCorrection.HomeworkId);

            if (existingCorrection != null)
            {

               
                    // Allow resubmission
                    existingCorrection.SubmittedAt = homeworkCorrection.SubmittedAt;
                    existingCorrection.Description = homeworkCorrection.Description;
                    existingCorrection.Status = HWStatusEnum.Submitted;
                    existingCorrection.SubjectId = homework.SubjectId;

                    _context.HomeworkCorrections.Update(existingCorrection);
                    await _context.SaveChangesAsync();

                    return existingCorrection;
                

                //  Do not allow resubmission if it's not "CorrectionRequired"
               
            }

            //  No previous correction — create new
            homeworkCorrection.Status = HWStatusEnum.Submitted;

            await _context.HomeworkCorrections.AddAsync(homeworkCorrection);
            await _context.SaveChangesAsync();

            await CreateHomeworkNotificationAsync(homework, homeworkCorrection.StudentId.Value);

            // Fetch complete correction with related entities
            var result = await _context.HomeworkCorrections
                .Include(h => h.Student).ThenInclude(s => s.Class)
                .Include(h => h.Subject)
                .Include(h => h.Homework).ThenInclude(hw => hw.Subject)
                .Include(h => h.Homework.Teacher)
                .Include(h => h.Homework.Division)
                .FirstOrDefaultAsync(h => h.HWCorectionId == homeworkCorrection.HWCorectionId);

            return result!;
        }

        //3-GETTING STATUS OF HOMEWORK OF  STUDENT//
        public async Task<List<StudentStausDTO>> GetAllHomeworkCorrectionsStatusOfStudentAsync(int studentId)
        {
            var homeworkCorrections = await _context.HomeworkCorrections
           .AsNoTracking()
                .Include(h => h.Student)
                .Include(h => h.Teacher)
                .Include(h => h.Homework)
                    .ThenInclude(hw => hw.Subject)
                .Include(h => h.Homework.Teacher)
                .Include(h => h.Homework.Class)
                .Include(h => h.Homework.Division)
                .Where(h => h.StudentId == studentId)
              .ToListAsync();

            return homeworkCorrections.Select(h => h.ToGetHomeworkCorrectionStatus()).ToList();
        }

        public async Task<List<StudentStausDTO>> GetAllHomeworkCorrectionsStatusOfStudentBySubjectIdAsync(int studentId, int subjectId)
        {
            var homeworkCorrections = await _context.HomeworkCorrections
                .AsNoTracking()
                .Include(h => h.Student)
                .Include(h => h.Teacher)
                .Include(h => h.Homework)
                    .ThenInclude(hw => hw.Subject)
                .Include(h => h.Homework.Teacher)
                .Include(h => h.Homework.Class)
                .Include(h => h.Homework.Division)
                .Where(h => h.StudentId == studentId && h.Homework.SubjectId == subjectId) // Filter by subjectId
                .ToListAsync();

            return homeworkCorrections.Select(h => h.ToGetHomeworkCorrectionStatus()).ToList();
        }

        public async Task<List<GetHomeworkDTO>> SearchHomeworksAsyncByTeacherId(
       string teacherId,
       int classId,
       int divisionId,
       int subjectId,
       DateOnly dueDate,
       string text = null,
       string searchTerm = null,
       string sortBy = "DueDate", // Default sorting by DueDate
       bool ascending = true) // Default to ascending
        {
            // Assuming you have access to your DbContext
            var homeworksQuery = _context.Homework.AsQueryable();

            // Apply filter for the teacherId
            if (!string.IsNullOrWhiteSpace(teacherId))
            {
                homeworksQuery = homeworksQuery.Where(h => h.TeacherId == teacherId);
            }

            // Apply filter for the text in description (this is now optional)
            if (!string.IsNullOrWhiteSpace(text))
            {
                homeworksQuery = homeworksQuery.Where(h => h.DescriptionText.Contains(text));
            }

            // New filtering logic for searchTerm against multiple properties
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                homeworksQuery = homeworksQuery.Where(h =>
                    h.DescriptionText.Contains(searchTerm) ||
                    h.Class.Name.Contains(searchTerm) ||
                    h.Division.Name.Contains(searchTerm) ||
                    h.Subject.Name.Contains(searchTerm) ||
                    (h.HomeworkId.ToString().Contains(searchTerm)));
            }

            // Check if dueDate is provided
            if (dueDate != default)
            {
                homeworksQuery = homeworksQuery.Where(h => h.DueDate == dueDate);
            }

            // Check if classId is provided
            if (classId > 0)
            {
                homeworksQuery = homeworksQuery.Where(h => h.classId == classId);
            }

            // Check if divisionId is provided
            if (divisionId > 0)
            {
                homeworksQuery = homeworksQuery.Where(h => h.DivisionId == divisionId);
            }

            // Check if subjectId is provided
            if (subjectId > 0)
            {
                homeworksQuery = homeworksQuery.Where(h => h.SubjectId == subjectId);
            }

            // Apply sorting
            homeworksQuery = ascending
                ? homeworksQuery.OrderBy(h => EF.Property<object>(h, sortBy))
                : homeworksQuery.OrderByDescending(h => EF.Property<object>(h, sortBy));

            // Select the homeworks into DTOs
            var homeworks = await homeworksQuery
                .Select(h => new GetHomeworkDTO
                {
                    HomeworkId = h.HomeworkId,
                    ClassId = h.Class.ClassId,
                    DivisionId = h.Division.DivisionId,
                    SubjectId = h.Subject.SubjectId,
                    DescriptionText = h.DescriptionText,
                    DescriptionFileName = h.DescriptionFileName,
                    TeacherId = h.TeacherId,
                    DueDate = h.DueDate,
                    TeacherName = $"{h.Teacher.FirstName} {h.Teacher.MiddleName} {h.Teacher.LastName}".Trim(),
                    SubjectName = h.Subject.Name,
                    ClassName = h.Class.Name,
                    DivisionName = h.Division.Name
                })
                .ToListAsync();

            return homeworks;
        }



        public async Task<ApiResponse> FilterHomeworkAsync(
      string teacherId,
      int? classId,
      int? divisionId,
      int? subjectId,
      string? descriptionKeyword,
      DateOnly? dueDate,
      int pageIndex,
      int pageSize)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(teacherId))
                    return new ApiResponse(false, "TeacherId is required", null);

                if (pageIndex < 1) pageIndex = 1;
                if (pageSize <= 0) pageSize = 10;

                var query = _context.Homework
                    .Include(h => h.Class)
                    .Include(h => h.Division)
                    .Include(h => h.Subject)
                    .Include(h => h.Teacher)
                    .Where(h => h.TeacherId == teacherId)
                    .AsQueryable();

                if (classId.HasValue && classId.Value != 0)
                    query = query.Where(h => h.classId == classId.Value);

                if (divisionId.HasValue && divisionId.Value != 0)
                    query = query.Where(h => h.DivisionId == divisionId.Value);

                if (subjectId.HasValue && subjectId.Value != 0)
                    query = query.Where(h => h.SubjectId == subjectId.Value);

                if (!string.IsNullOrEmpty(descriptionKeyword))
                    query = query.Where(h => EF.Functions.Like(h.DescriptionText, $"%{descriptionKeyword}%"));

                if (dueDate.HasValue)
                    query = query.Where(h => h.DueDate == dueDate.Value);

                var totalCount = await query.CountAsync();

                var results = await query
     .OrderByDescending(h => h.DueDate)
     .Skip((pageIndex - 1) * pageSize)
     .Take(pageSize)
     .Select(h => new HomeworkFilterDto
     {
         ClassId = h.classId,
         ClassName = h.Class.Name,
         DivisionId = h.DivisionId,
         DivisionName = h.Division.Name,
         SubjectId = h.SubjectId,
         SubjectName = h.Subject.Name,
         DescriptionText = h.DescriptionText,
         DueDate = h.DueDate
     })
     .ToListAsync();

                var paginated = new PaginatedList<HomeworkFilterDto>(
                    results, pageIndex, (int)Math.Ceiling((double)totalCount / pageSize), totalCount
                );

                return new ApiResponse(true, "Homework data fetched successfully", paginated);

            }
            catch (Exception ex)
            {
                return new ApiResponse(false, $"Error: {ex.Message}", null);
            }
        }

        public async Task<bool> SendHomeworkNotificationAsync(CreateNotificationDTO dto)
        {
            var homework = await _context.Homework
        .FirstOrDefaultAsync(h => h.HomeworkId == dto.HomeworkId);
            if (homework == null)
                return false;
            var student = await _context.Students
                   .Include(s => s.ParentStudents) // Ensure this navigation property exists
                   .FirstOrDefaultAsync(s => s.StudentId == dto.StudentId);
            if (student == null)
                return false;

            var notification = new TeacherHomeworkNotification
            {
                HomeworkId = dto.HomeworkId,
                NotificationContent = dto.NotificationContent,
                studentId = dto.StudentId,
                TeacherId = dto.TeacherId,
                //ParentId = dto.ParentId,
                SentAt = DateTime.Now
            };

            await _context.TeacherHomeworkNotification.AddAsync(notification);
            // Step 3: Create notifications for parents

            string studentFullName = $"{student.FirstName} {(string.IsNullOrEmpty(student.MiddelName) ? "" : student.MiddelName + " ")}{student.LastName}";
            string dueDateStr = homework.DueDate.ToString("dd MMM yyyy");
            var parentNotifications = student.ParentStudents.Select(ps => new Notification
            {
                Title = "Homework Submission Alert",
                Message = $"{studentFullName} has to submit homework on {dueDateStr}",
                Sender = dto.TeacherId,
                ParentId = ps.ParentId,
                
                CreatedAt = DateTime.UtcNow
            }).ToList();

            await _context.Notifications.AddRangeAsync(parentNotifications);

            await _context.SaveChangesAsync();
           
            return true;
        }
        public async Task<HomeworkSummaryResponseDTO> GetHomeworkStatsSummaryAsync(string teacherId, int classId, int divisionId)
        {
            var homeworks = await _context.Homework
                .Where(h => h.TeacherId == teacherId
                            && h.classId == classId
                            && h.DivisionId == divisionId)
                .Include(h => h.HomeworkCorrection).Include(h => h.Subject).Include(h=>h.Class).Include(h=>h.Division)
                .ToListAsync();

            var totalStudents = await _context.Students
                .Where(s => s.ClassId == classId && s.DivisionId == divisionId)
                .CountAsync();

            var today = DateOnly.FromDateTime(DateTime.Today);

            var homeworkStats = homeworks.Select(h =>
            {
                int submittedCount = h.HomeworkCorrection
                    .Select(c => c.StudentId)
                    .Distinct()
                    .Count();

                double completionRate = totalStudents == 0 ? 0 : ((double)submittedCount / totalStudents) * 100;

                string status;
                if (h.DueDate < today && submittedCount < totalStudents)
                    status = "Overdue";
                else if (submittedCount >= totalStudents)
                    status = "Completed";
                else
                    status = "Active";

                return new HomeworkStatsDTO
                {
                    HomeworkId = h.HomeworkId,
                    DescriptionText = h.DescriptionText,
                    Decriptionfile = h.DescriptionFileName,

                    DueDate = h.DueDate,
                    Status = status,
                    subjectId=h.SubjectId,
                    subjectName=h.Subject.Name,
                    classid=h.classId,
                    classname=h.Class.Name,
                    divisionid=h.DivisionId,
                    divisionname=h.Division.Name,
                    assigneddate=h.CreatedDate,
                    
                    TotalStudents = totalStudents,
                    StudentsSubmitted = submittedCount,
                    CompletionRate = Math.Round(completionRate, 2)
                };
            }).ToList();

            var avgCompletionRate = homeworkStats.Count > 0
                ? homeworkStats.Average(h => h.CompletionRate)
                : 0;

            return new HomeworkSummaryResponseDTO
            {
                TotalHomework = homeworkStats.Count,
                AverageCompletionRate = Math.Round(avgCompletionRate, 2),
                Homeworks = homeworkStats
            };
        }
        public async Task<HomeworkDetailDTO?> GetHomeworkDetailsAsync(int homeworkId)
        {
            var homework = await _context.Homework
                .Include(h => h.Subject).Include(h=>h.Class).Include(h=>h.Division)
                .Include(h => h.HomeworkCorrection)
                .FirstOrDefaultAsync(h => h.HomeworkId == homeworkId);

            if (homework == null) return null;

            var students = await _context.Students
                .Where(s => s.ClassId == homework.classId && s.DivisionId == homework.DivisionId && !s.IsDeleted)
                .ToListAsync();

            // Get all corrections for this homework as a dictionary: studentId -> correction
            var correctionsDict = homework.HomeworkCorrection
                .GroupBy(c => c.StudentId)
                .ToDictionary(g => g.Key, g => g.FirstOrDefault());

            var studentStatuses = students.Select(s =>
            {
                correctionsDict.TryGetValue(s.StudentId, out var correction);

                return new StudentHomeworkStatusDTO
                {
                    StudentId = s.StudentId,
                    StudentName = $"{s.FirstName} {s.MiddelName} {s.LastName}".Trim(),
                    StudentProfileImage=s.ProfileImageName,
                    Status = correction != null ? "Submitted" : "Pending",
                    submitmode = correction != null ? correction.submitmode.ToString() : null,

                    SubmittedDate = correction?.SubmittedAt, 
                    submittedfile=correction?.SubmittedFileName,// This assumes your HomeworkCorrection table has this column
                };
            }).ToList();

            int totalStudents = students.Count;
            int studentsSubmitted = correctionsDict.Count;

            string overallStatus;
            var today = DateOnly.FromDateTime(DateTime.Today);
            if (homework.DueDate < today && studentsSubmitted < totalStudents)
                overallStatus = "Overdue";
            else if (studentsSubmitted >= totalStudents)
                overallStatus = "Completed";
            else
                overallStatus = "Active";

            double completionRate = totalStudents == 0 ? 0 : ((double)studentsSubmitted / totalStudents) * 100;

            return new HomeworkDetailDTO
            {
                HomeworkId = homework.HomeworkId,
                DescriptionText = homework.DescriptionText,
                submittedfile=homework.DescriptionFileName,
                SubjectName = homework.Subject?.Name ?? "Unknown",
                classid=homework.Class.ClassId,
                classname=homework.Class.Name,
                divisionid=homework.Division.DivisionId,
                divisionname=homework.Division.Name,
                DueDate = homework.DueDate,
                AssignedDate=homework.CreatedDate,
                TotalStudents = totalStudents,
                StudentsSubmitted = studentsSubmitted,
                CompletionRate = Math.Round(completionRate, 2),
                Status = overallStatus,
                Students = studentStatuses
            };
        }
        private async Task CreateHomeworkNotificationAsync(Homework homework, int studentId)
        {
            var teacherId = homework.TeacherId;

            // Student name
            var studentName = await _context.Students
                .Where(s => s.StudentId == studentId)
                .Select(s =>
                    (s.FirstName ?? "") +
                    (string.IsNullOrEmpty(s.MiddelName) ? " " : " " + s.MiddelName + " ") +
                    (s.LastName ?? ""))
                .FirstOrDefaultAsync();

            string title = "Homework Submitted";
            string message = $"{studentName} has submitted homework for {homework.DescriptionText}";

            //  Use the common notification handler (recommended)
            await _commonNotificationService.HandleNotificationsAsync(
                homework.schoolId.Value,          // School ID (int)
                "Homework Assigned",              // MUST match Notificationcontrol.NotificationName
                title,                            // Title shown to teacher
                message,                          // Body shown to teacher
                new List<string> { teacherId },   // Teachers
                null,                             // Parents
                null                              // SuperAdmins
            );
        }

        public async Task<List<StudentSubjectHomeworkCountDto>> GetStudentHomeworkCountAsync(int studentId)
        {
            //  Get student details
            var student = await _context.Students
                .Where(s => s.StudentId == studentId)
                .Select(s => new { s.ClassId, s.DivisionId, s.StudentId })
                .FirstOrDefaultAsync();

            if (student == null)
                throw new Exception("Student not found.");

            //  Get all homeworks for the student's class & division
            var homeworks = await _context.Homework
                .Include(h => h.Subject)
                .Include(h => h.HomeworkCorrection)
                .Where(h => h.classId == student.ClassId && h.DivisionId == student.DivisionId)
                .ToListAsync();

            //  Group by subject and count *pending* homeworks for each subject
            var subjectWiseCounts = homeworks
                .GroupBy(h => new { h.SubjectId, h.Subject.Name })
                .Select(g => new StudentSubjectHomeworkCountDto
                {
                    SubjectId = g.Key.SubjectId,
                    SubjectName = g.Key.Name,
                    HomeworkCount = g.Count(h => !h.HomeworkCorrection.Any(c => c.StudentId == student.StudentId))
                })
                .ToList();

            return subjectWiseCounts;
        }


    }
}

