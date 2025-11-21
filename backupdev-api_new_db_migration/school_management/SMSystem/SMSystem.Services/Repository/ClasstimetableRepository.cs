using DocumentFormat.OpenXml.VariantTypes;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ClasstimetableDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using System.Diagnostics;
using System.Globalization;
using System.Xml;

namespace SMSystem.Services.Repository
{
    public class ClasstimetableRepository : ClasstimetableInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly DivisionInterface _division;
        private readonly ClassInterface _classes;
        private readonly SubjectInterface _sub;
        private readonly StudentInterface _stud;
        private readonly UserManager<Applicationuser> _teacher;

        public ClasstimetableRepository(ApplicationDbContext context, DivisionInterface division, ClassInterface classes, SubjectInterface sub, UserManager<Applicationuser> teacher,StudentInterface stud)
        {
            _context = context;
            _division = division;
            _classes = classes;
            _sub = sub;
            _teacher = teacher;
            _stud = stud;
        }
        public async Task<ClassTimetable> CreateTimetablesAsync(ClassTimetable timetable)
        {
            var division = await _division.GetDivisionByIdAsync(timetable.divisionId);
            if (division == null)
            {
                throw new KeyNotFoundException($"Division with ID {timetable.divisionId} not found.");
            }

            var clss = await _classes.GetClassByIdAsync(timetable.classId);
            if (clss == null)
            {
                throw new KeyNotFoundException($"Class with ID {timetable.classId} not found.");
            }

            var sub = await _sub.GetSubjectByIdAsync(timetable.subId);
            if (sub == null)
            {
                throw new KeyNotFoundException($"Subject with ID {timetable.subId} not found.");
            }

            var teach = await _teacher.FindByIdAsync(timetable.teacherId);
            if (teach == null)
            {
                throw new KeyNotFoundException($"Teacher with ID {timetable.teacherId} not found.");
            }
            School? school = await _context.Schools.FindAsync(timetable.schoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");

            AcademicYear? academic = await _context.AcademicYear.FindAsync(timetable.academicyearId);
            if (academic == null) throw new KeyNotFoundException("Academic year Not found");


            // Parse timetable times before querying the database
            DateTime timeFrom = ParseTime(timetable.TimeFrom);
            DateTime timeTo = ParseTime(timetable.TimeTo);

            // Check for existing timetables in the same class and division for the same day
            var existingTimetables = await _context.classtimetables
                .Where(t => t.classId == timetable.classId
                            && t.divisionId == timetable.divisionId
                            && t.Day == timetable.Day&&t.academicyearId==timetable.academicyearId)
                .ToListAsync();

            // Check for conflicts (same time slot within the same class and division)
            var isConflict = existingTimetables.Any(t =>
                ParseTime(t.TimeFrom).TimeOfDay == timeFrom.TimeOfDay
                && ParseTime(t.TimeTo).TimeOfDay == timeTo.TimeOfDay);

            if (isConflict)
            {
                throw new InvalidOperationException("A timetable already exists for the specified time slot.");
            }

            // Fetch all timetables for the same teacher and day to check for scheduling conflicts
            var teacherTimetables = await _context.classtimetables
                .Where(t => t.teacherId == timetable.teacherId
                            && t.Day == timetable.Day&&t.academicyearId==timetable.academicyearId)
                .ToListAsync();

            // Check if the teacher is already assigned to another class or division for the same time slot
            var teacherConflict = teacherTimetables.Any(t =>
                ParseTime(t.TimeFrom).TimeOfDay < timeTo.TimeOfDay
                && ParseTime(t.TimeTo).TimeOfDay > timeFrom.TimeOfDay);

            if (teacherConflict)
            {
                throw new InvalidOperationException("Teacher is already assigned to another class or division during this time slot.");
            }

            // Save the times back to the timetable in the chosen format (e.g., 24-hour format)
            timetable.TimeFrom = timeFrom.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
            timetable.TimeTo = timeTo.ToString("HH:mm:ss", CultureInfo.InvariantCulture);

            await _context.classtimetables.AddAsync(timetable);
            await _context.SaveChangesAsync();
            return timetable;
        }

        private DateTime ParseTime(string time)
        {
            // Normalize the time string by ensuring a space before AM/PM
            time = NormalizeTimeString(time);

            var formats = new[]
            {
        "HH:mm:ss",        // 24-hour format with seconds
        "HH:mm",           // 24-hour format without seconds
        "hh:mm:ss tt",     // 12-hour format with seconds
        "hh:mm tt",        // 12-hour format without seconds
        "h:mm tt",         // 12-hour format single digit hour
        "H:mm"             // 24-hour format single digit hour
    };

            if (DateTime.TryParseExact(time, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedTime))
            {
                return parsedTime;
            }

            throw new FormatException($"Time string '{time}' was not recognized as a valid DateTime.");
        }

        public async Task<List<ClassTimetable>> GetAllTimetablesAsync()
        {
            var filteredTimetables= await _context.classtimetables
        .Include(t => t.Class)       // Include Class entity
        .Include(t => t.division)    // Include Division entity
        .Include(t => t.subject)     // Include Subject entity
        .Include(t => t.teacher)     // Include Teacher entity
        .ToListAsync();
            var sortedTimetables = filteredTimetables
               .OrderBy(t => ConvertToTimeSpan(t.TimeFrom))
               .ToList();

            Console.WriteLine("Filtered TimeTable: ", sortedTimetables);
            return sortedTimetables;
        }
        public async Task<IEnumerable<ClassTimetable>> GetTimetablesAsync(int ClassId, int DivisionId, int schoolId, int academicYearId)
        {
            var division = await _division.GetDivisionByIdAsync(DivisionId);
            if (division == null)
            {
                throw new KeyNotFoundException($"Division with ID {DivisionId} not found.");
            }

            var clss = await _classes.GetClassByIdAsync(ClassId);
            if (clss == null)
            {
                throw new KeyNotFoundException($"Class with ID {ClassId} not found.");
            }
            School? school = await _context.Schools.FindAsync(schoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");

            AcademicYear? academic = await _context.AcademicYear.FindAsync(academicYearId);
            if (academic == null) throw new KeyNotFoundException("Academic year Not found");

            // Fetch and filter timetables
            var filteredTimetables = await _context.classtimetables
                .Include(e => e.Class)
                .Include(e => e.division)
                .Include(e => e.subject)
                .Include(e => e.teacher).Include(e => e.AcademicYear)  // Ensure AcademicYear is included
            .ThenInclude(a => a.School)
                .Where(e => e.classId == ClassId && e.divisionId == DivisionId && e.academicyearId == academicYearId // Filter by AcademicYear
            && e.AcademicYear.SchoolId == schoolId)
                .ToListAsync();
            if (!filteredTimetables.Any())
            {
                throw new KeyNotFoundException($"No timetables found for Class ID {ClassId} and Division ID {DivisionId}.");
            }

            // Sort by time using TimeSpan
            var sortedTimetables = filteredTimetables
                .OrderBy(t => ConvertToTimeSpan(t.TimeFrom))
                .ToList();
            if (filteredTimetables == null)
            {
                throw new KeyNotFoundException($"Timetables for {ClassId} {DivisionId} not found.");
            }


            Console.WriteLine("Filtered TimeTable: ", sortedTimetables);
            return sortedTimetables;
        }

        // Make ConvertToTimeSpan an instance method
        private static TimeSpan ConvertToTimeSpan(string time)
        {
            if (string.IsNullOrWhiteSpace(time))
            {
                throw new ArgumentException("Time string is null or empty.");
            }

            var formats = new[]
            {
        "HH:mm:ss",        // 24-hour format with seconds
        "HH:mm",           // 24-hour format without seconds
        "hh:mm:ss tt",     // 12-hour format with seconds
        "hh:mm tt"         // 12-hour format without seconds
    };

            time = time?.Trim();

            // Handle case where AM/PM is not separated by a space
            if (time.EndsWith("AM") || time.EndsWith("PM"))
            {
                if (!time.Contains(" "))
                {
                    time = time.Insert(time.Length - 2, " ");
                }
            }

            // Attempt to parse using various formats
            foreach (var format in formats)
            {
                if (DateTime.TryParseExact(time, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDateTime))
                {
                    return parsedDateTime.TimeOfDay;
                }
            }

            // Logging and throwing exception if parsing fails
            Console.WriteLine($"Failed to parse time string: '{time}'");
            throw new FormatException($"String '{time}' was not recognized as a valid TimeSpan.");
        }
        private static string NormalizeTimeString(string time)
        {
            // Ensure the time string has a space before AM/PM if it's in 12-hour format
            if (time.EndsWith("AM", StringComparison.OrdinalIgnoreCase) || time.EndsWith("PM", StringComparison.OrdinalIgnoreCase))
            {
                if (!time.Contains(" "))
                {
                    time = time.Insert(time.Length - 2, " ");
                }
            }

            return time.Trim();
        }

        //public async Task<ClassTimetable?> UpdateTimetableAsync(int Id, ClassTimetable timetable)
        //{
        //    var division = await _division.GetDivisionByIdAsync(timetable.divisionId);
        //    var clss = await _classes.GetClassByIdAsync(timetable.classId);
        //    var sub = await _sub.GetSubjectByIdAsync(timetable.subId);
        //    var teach = await _teacher.FindByIdAsync(timetable.teacherId);

        //    if (division is null)
        //    {
        //        return null;
        //    }
        //    if (clss is null) return null;
        //    if (sub is null) return null;
        //    if (teach is null) return null;
        //    var existingTimetable = await _context.classtimetables
        //           .FirstOrDefaultAsync(t => t.teacherId == timetable.teacherId
        //           && t.TimeFrom == timetable.TimeFrom && t.TimeTo == timetable.TimeTo
        //           && t.Day == timetable.Day); // Assuming you have a Day property to check for the same day


        //    if (existingTimetable != null)
        //    {
        //        // Teacher is already assigned to a class in the same period
        //        return null;
        //    }
        //    var ttable = await _context.classtimetables.FirstOrDefaultAsync(e => e.classtimetableId == Id);
        //    if (ttable is null) return null;
        //    ttable.Day = timetable.Day;
        //    ttable.TimeFrom = timetable.TimeFrom;
        //    ttable.TimeTo = timetable.TimeTo;
        //    ttable.subId = timetable.subId;
        //    ttable.classId = timetable.classId;
        //    ttable.divisionId = timetable.divisionId;
        //    ttable.teacherId = timetable.teacherId;
        //    await _context.SaveChangesAsync();
        //    return ttable;

        //}
        public async Task<ClassTimetable> UpdateTimetableAsync(int Id, ClassTimetable timetable)
        {
            // Validate Division
            var division = await _division.GetDivisionByIdAsync(timetable.divisionId);
            if (division is null)
            {
                throw new KeyNotFoundException($"Division with ID {timetable.divisionId} not found.");
            }

            // Validate Class
            var clss = await _classes.GetClassByIdAsync(timetable.classId);
            if (clss is null)
            {
                throw new KeyNotFoundException($"Class with ID {timetable.classId} not found.");
            }

            // Validate Subject
            var sub = await _sub.GetSubjectByIdAsync(timetable.subId);
            if (sub is null)
            {
                throw new KeyNotFoundException($"Subject with ID {timetable.subId} not found.");
            }

            // Validate Teacher
            var teach = await _teacher.FindByIdAsync(timetable.teacherId);
            if (teach is null)
            {
                throw new KeyNotFoundException($"Teacher with ID {timetable.teacherId} not found.");
            }

            // Find the existing timetable to update
            var ttable = await _context.classtimetables.FirstOrDefaultAsync(e => e.classtimetableId == Id);
            if (ttable is null)
            {
                throw new KeyNotFoundException($"Timetable with ID {Id} not found.");
            }

            // Function to parse time in either 12-hour or 24-hour format
            DateTime ParseTime(string time)
            {
                // Normalize the time string by ensuring a space before AM/PM
                time = NormalizeTimeString(time);

                var formats = new[]
                {
        "HH:mm:ss",        // 24-hour format with seconds
        "HH:mm",           // 24-hour format without seconds
        "hh:mm:ss tt",     // 12-hour format with seconds
        "hh:mm tt",        // 12-hour format without seconds
        "h:mm tt",         // 12-hour format single digit hour
        "H:mm"             // 24-hour format single digit hour
    };

                // Attempt to parse using the defined formats
                if (DateTime.TryParseExact(time, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedTime))
                {
                    return parsedTime;
                }

                throw new FormatException($"Time string '{time}' was not recognized as a valid DateTime.");
            }
            // Parse the times in the input timetable
            DateTime timeFrom = ParseTime(timetable.TimeFrom);
            DateTime timeTo = ParseTime(timetable.TimeTo);

            // Exclude the current timetable from conflict checks
            var existingTimetables = await _context.classtimetables
                .Where(t => t.classId == timetable.classId
                    && t.divisionId == timetable.divisionId
                    && t.Day == timetable.Day
                    && t.classtimetableId != Id)  // Exclude the current timetable
                .ToListAsync();

            // Check for timetable conflicts
            var isConflict = existingTimetables.Any(t =>
                ParseTime(t.TimeFrom).TimeOfDay == timeFrom.TimeOfDay
                && ParseTime(t.TimeTo).TimeOfDay == timeTo.TimeOfDay);

            if (isConflict)
            {
                throw new InvalidOperationException("A timetable conflict exists for the specified time slot.");
            }

            // Check for teacher conflict
            var existingTimetable = await _context.classtimetables
                .FirstOrDefaultAsync(t => t.teacherId == timetable.teacherId
                    && t.TimeFrom == timetable.TimeFrom && t.TimeTo == timetable.TimeTo
                    && t.Day == timetable.Day
                    && t.classtimetableId != Id); // Exclude the current timetable

            if (existingTimetable != null)
            {
                throw new InvalidOperationException("Teacher is already assigned to a class in the same period.");
            }

            // Update the timetable details
            ttable.Day = timetable.Day;
            ttable.TimeFrom = timeFrom.ToString("HH:mm:ss", CultureInfo.InvariantCulture); // Save in 24-hour format
            ttable.TimeTo = timeTo.ToString("HH:mm:ss", CultureInfo.InvariantCulture);     // Save in 24-hour format
            ttable.subId = timetable.subId;
            ttable.classId = timetable.classId;
            ttable.divisionId = timetable.divisionId;
            ttable.teacherId = timetable.teacherId;

            await _context.SaveChangesAsync();
            return ttable;    }

        public async Task<IEnumerable<ClassTimetable>> GetAllTimetablesByTeacherIdAsync(string teacherId)
        {
            var teach = await _teacher.FindByIdAsync(teacherId);
            if (teach == null)
            {
                throw new KeyNotFoundException($"Teacher with ID {teacherId} not found.");
            }

            var filteredTimetables = await _context.classtimetables
                .Include(t => t.Class) // Assuming you have navigation properties
                .Include(t => t.division)
                .Include(t => t.subject)
                .Include(t => t.teacher)
                .Where(t => t.teacherId == teacherId)
                  .OrderBy(t => t.TimeFrom)
                .ToListAsync();
            
            var sortedTimetables = filteredTimetables
                .OrderBy(t => ConvertToTimeSpan(t.TimeFrom))
                .ToList();
            return sortedTimetables;
        }
        public async Task<IEnumerable<ClassTimetable>> GetTimetablesByTeacherClassDivisionAsync(string teacherId, int classId, int divisionId)
        {
            var division = await _division.GetDivisionByIdAsync(divisionId);
            if (division == null)
            {
                throw new KeyNotFoundException($"Division with ID {divisionId} not found.");
            }

            var clss = await _classes.GetClassByIdAsync(classId);
            if (clss == null)
            {
                throw new KeyNotFoundException($"Class with ID {classId} not found.");
            }
           
            var teach = await _teacher.FindByIdAsync(teacherId);
            if (teach == null)
            {
                throw new KeyNotFoundException($"Teacher with ID {teacherId} not found.");
            }
           var filteredTimetables =await _context.classtimetables
            .Include(t => t.Class)
            .Include(t => t.division)
            .Include(t => t.subject)         
            .Include(t => t.teacher)
            .Where(t => t.teacherId == teacherId && t.classId == classId && t.divisionId == divisionId)
            .OrderBy(t => t.TimeFrom)
            .ToListAsync();
            var sortedTimetables = filteredTimetables
    .OrderBy(t => ConvertToTimeSpan(t.TimeFrom))
    .ToList();
            return sortedTimetables;
        }
        //public async Task<IEnumerable<Teacher>> GetTeachersBySubjectIdAsync(int subjectId)
        //{
        //    return await _context.Teacher
        //       // Assuming you have navigation properties

        //       .Include(t => t.Subject)

        //       .Where(t => t.SubjectId == subjectId)
        //       .ToListAsync();
        //}
        public async Task<List<TeacherSubject>> GetTeachersBySubjectIdAsync(int subjectId)
        {
            var sub = await _sub.GetSubjectByIdAsync(subjectId);
            if (sub == null)
            {
                throw new KeyNotFoundException($"Subject with ID {subjectId} not found.");
            }

            var teachersubject = await _context.TeacherSubjects
            .Where(ts => ts.subjectId == subjectId)
            .Include(ts => ts.Teacher)
            .Include(ts => ts.Subject)
            .ToListAsync();
            return teachersubject;
        }
        public async Task<List<ClassTimetable>> GetTimetablesByStudentIdAsync(int studentId)
        {
            var student = await _stud.GetStudentByIdAsync(studentId);
            if (student == null)
            {
                throw new KeyNotFoundException($"Student with ID {studentId} not found.");
            }

            // Fetch student's class and division
            var students = await _context.Students
                .Where(s => s.StudentId == studentId)
                .Select(s => new { s.ClassId, s.DivisionId })
                .FirstOrDefaultAsync();

            if (students == null)
                return new List<ClassTimetable>();

            // Fetch timetables for the class and division
            return await _context.classtimetables
                .Where(ct => ct.classId == student.ClassId && ct.divisionId == student.DivisionId)
                .Include(ct => ct.division)
                .Include(ct => ct.Class)
                .Include(ct => ct.Class.Students)
                .Include(ct => ct.subject)
                .Include(ct => ct.teacher)
                .OrderBy(t => t.TimeFrom)
                .ToListAsync();
        }
        public async Task<ClassTimetable?> ClasstimetabledeleteAsync(int id)
        {    
            var table = await _context.classtimetables.FirstOrDefaultAsync(c => c.classtimetableId == id);
            if (table is null) return null;

            _context.classtimetables.Remove(table);
            await _context.SaveChangesAsync();
            return table;

        }
        public async Task<ClassTimetable> GetTimetableByIdAsync(int id)
        {
            var timetable = await _context.classtimetables
                .Include(t => t.Class)       // Include Class entity
                .Include(t => t.division)    // Include Division entity
                .Include(t => t.subject)     // Include Subject entity
                .Include(t => t.teacher)     // Include Teacher entity
                .FirstOrDefaultAsync(t => t.classtimetableId == id);

            return timetable;
        }



    }
}


