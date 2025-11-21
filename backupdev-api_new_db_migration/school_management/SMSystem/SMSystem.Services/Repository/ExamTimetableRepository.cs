using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;
using SMSystem.Entity.ModelDTO.ResultsDTO;
using Microsoft.AspNetCore.Identity;
using SMSystem.Entity.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DocumentFormat.OpenXml.InkML;
using Humanizer;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using SMSystem.Services.Mappers;
using DocumentFormat.OpenXml.VariantTypes;
using Microsoft.EntityFrameworkCore.Storage;
using System.Xml;
using System.Globalization;
using System.Text.RegularExpressions;
using SMSystem.Entity.ModelDTO.ClasstimetableDTO;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SMSystem.Services.Repository
{
    public class ExamTimetableRepository : ExamTimeTableInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly DivisionInterface _division;
        private readonly ClassInterface _classes;
        private readonly SubjectInterface _sub;
        private readonly UserManager<Applicationuser> _userManager;


        public ExamTimetableRepository(ApplicationDbContext context, DivisionInterface division, ClassInterface classes, SubjectInterface sub, UserManager<Applicationuser> userManager)
        {
            _context = context;
            _classes = classes;
            _division = division;
            _sub = sub;
            _userManager = userManager;

        }

        public async Task<ExamTimeTable> CreateExamAsync(CreateExam dto)
        {
            // Validate related entities
            var school = await _context.Schools.FindAsync(dto.SchoolId);
            if (school == null) throw new KeyNotFoundException("Invalid SchoolId");

            var classObj = await _context.Classes.FindAsync(dto.ClassId);
            if (classObj == null) throw new KeyNotFoundException("Invalid ClassId");
            if (classObj.SchoolId != dto.SchoolId)
                throw new KeyNotFoundException($"ClassId {dto.ClassId} does not belong to SchoolId {dto.SchoolId}");

            var academicYear = await _context.AcademicYear.FindAsync(dto.AcademicYearId);
            if (academicYear == null) throw new KeyNotFoundException("Invalid AcademicYearId");
            if (academicYear.SchoolId != dto.SchoolId)
                throw new ArgumentException($"AcademicYearId {dto.AcademicYearId} does not belong to SchoolId {dto.SchoolId}");
            if (dto.FromDate < academicYear.StartDate || dto.FromDate > academicYear.EndDate)
                throw new ArgumentException($"FromDate must fall within the academic year ({academicYear.StartDate:dd-MM-yyyy} to {academicYear.EndDate:yyyy-MM-dd}).");

            if (dto.ToDate < academicYear.StartDate || dto.ToDate > academicYear.EndDate)
                throw new ArgumentException($"ToDate must fall within the academic year ({academicYear.StartDate:dd-MM-yyyy} to {academicYear.EndDate:dd-MM-yyyy}).");

            //  Check if an overlapping exam already exists for this class and academic year
            bool examExists = await _context.examtimetables.AnyAsync(e =>
                e.classid == dto.ClassId &&
                e.academicyearid == dto.AcademicYearId &&
                e.schoolId == dto.SchoolId &&
                (
                    (dto.FromDate >= e.fromdate && dto.FromDate <= e.todate) ||
                    (dto.ToDate >= e.fromdate && dto.ToDate <= e.todate) ||
                    (e.fromdate >= dto.FromDate && e.fromdate <= dto.ToDate)
                ));

            if (examExists)
                throw new ArgumentException("An exam already exists for this class and academic year within the given date range.");

            foreach (var subject in dto.ExamSubjects)
            {
                var sub = await _context.Subject.FindAsync(subject.SubjectId);
                if (sub == null)
                    throw new KeyNotFoundException($"Invalid SubjectId: {subject.SubjectId}");

                var isSubjectAllocated = await _context.TeacherAllocations.AnyAsync(a =>
                    a.SubjectId == subject.SubjectId &&
                    a.ClassId == dto.ClassId &&
                    a.SchoolId == dto.SchoolId
                );

                if (!isSubjectAllocated)
                    throw new ArgumentException($"SubjectId {subject.SubjectId} is not allocated to ClassId {dto.ClassId} in SchoolId {dto.SchoolId}");

                if (subject.ExamDate < dto.FromDate || subject.ExamDate > dto.ToDate)
                    throw new ArgumentException($"ExamDate {subject.ExamDate:yyyy-MM-dd} for SubjectId {subject.SubjectId} must be between FromDate {dto.FromDate:yyyy-MM-dd} and ToDate {dto.ToDate:dd-MM-yyyy}");

                //  Strict duration validation
                if (!TimeSpan.TryParseExact(subject.Duration, "hh\\:mm", null, out var duration))
                {
                    throw new ArgumentException($"Invalid duration format for SubjectId {subject.SubjectId}. Expected HH:mm (e.g., 02:30).");
                }

                if (duration.TotalHours > 8)
                    throw new ArgumentException($"Duration {duration.TotalHours} hours for SubjectId {subject.SubjectId} exceeds the 8-hour limit.");

                //  Minimum marks must be <= Total marks
                if (subject.ExamMinimumMarks > subject.ExamTotalMarks)
                    throw new ArgumentException($"Minimum marks ({subject.ExamMinimumMarks}) cannot be greater than total marks ({subject.ExamTotalMarks}) for SubjectId {subject.SubjectId}.");
            }

            //  In-memory overlap check within the request itself
            foreach (var group in dto.ExamSubjects.GroupBy(e => e.ExamDate))
            {
                var subjectsOnSameDay = group.ToList();

                for (int i = 0; i < subjectsOnSameDay.Count; i++)
                {
                    var current = subjectsOnSameDay[i];
                    if (!TimeSpan.TryParse(current.ExamStartTime, out var startTime1))
                        throw new ArgumentException($"Invalid ExamStartTime format for SubjectId {current.SubjectId}");

                    if (!TimeSpan.TryParseExact(current.Duration, "hh\\:mm", null, out var duration1))
                        throw new ArgumentException($"Invalid duration format for SubjectId {current.SubjectId}. Expected HH:mm.");

                    var endTime1 = startTime1 + duration1;

                    for (int j = i + 1; j < subjectsOnSameDay.Count; j++)
                    {
                        var other = subjectsOnSameDay[j];
                        if (!TimeSpan.TryParse(other.ExamStartTime, out var startTime2))
                            throw new ArgumentException($"Invalid ExamStartTime format for SubjectId {other.SubjectId}");

                        if (!TimeSpan.TryParseExact(other.Duration, "hh\\:mm", null, out var duration2))
                            throw new ArgumentException($"Invalid duration format for SubjectId {other.SubjectId}. Expected HH:mm.");

                        var endTime2 = startTime2 + duration2;

                        bool isOverlapping = startTime1 < endTime2 && startTime2 < endTime1;
                        if (isOverlapping)
                        {
                            throw new ArgumentException($"More than one exam cannot be scheduled at the same date and time: {current.ExamDate:dd-MM-yyyy} {current.ExamStartTime}.");
                        }
                    }
                }
            }


            // Check at least one subject has exam on FromDate and ToDate
            bool hasFromDate = dto.ExamSubjects.Any(s => s.ExamDate == dto.FromDate);
            bool hasToDate = dto.ExamSubjects.Any(s => s.ExamDate == dto.ToDate);

            if (!hasFromDate)
                throw new ArgumentException($"At least one subject must have an exam on the FromDate: {dto.FromDate:dd-MM-yyyy}");

            if (!hasToDate)
                throw new ArgumentException($"At least one subject must have an exam on the ToDate: {dto.ToDate:dd-MM-yyyy}");

            var today = DateOnly.FromDateTime(DateTime.Today);

            if (dto.FromDate == null || dto.ToDate == null)
                throw new ArgumentException("FromDate and ToDate are required.");

            if (dto.FromDate < today)
                throw new ArgumentException("FromDate cannot be in the past.");

            if (dto.ToDate < today)
                throw new ArgumentException("ToDate cannot be in the past.");

            if (dto.ToDate < dto.FromDate)
                throw new ArgumentException("ToDate cannot be earlier than FromDate.");

            //  Create ExamTimeTable
            var exam = new ExamTimeTable
            {
                ExamName = dto.ExamName,
                schoolId = dto.SchoolId,
                academicyearid = dto.AcademicYearId,
                classid = dto.ClassId,
                fromdate = dto.FromDate,
                todate = dto.ToDate,
                ExamPublished = false,
            };

            _context.examtimetables.Add(exam);
            await _context.SaveChangesAsync(); // Save to get ExamID

            var addedSubjectIds = new HashSet<int>();

            foreach (var sub in dto.ExamSubjects)
            {
                if (!addedSubjectIds.Add(sub.SubjectId))
                    throw new ArgumentException($"Duplicate Subjects  is not allowed for the same exam.");

                var examSubject = new Examsubjects
                {
                    ExamDate = sub.ExamDate,
                    ExamStartTime = sub.ExamStartTime,
                    Duration = sub.Duration,
                    ExamTotalMarks = sub.ExamTotalMarks,
                    ExamMinimumMarks = sub.ExamMinimumMarks,
                    SubjectId = sub.SubjectId,
                    examId = exam.ExamID
                };

                _context.examsubjects.Add(examSubject);
            }

            await _context.SaveChangesAsync();
            return exam;
        }

        public async Task<List<Examdetailsdto>> GetExamOverviewBySchoolIdAsync(int schoolId)
        {
            var exams = await _context.examtimetables
                .Where(e => e.schoolId == schoolId)
                .Include(e => e.Class)
                .Include(e => e.examsubjects) // assuming navigation property like: public ICollection<Examsubjects> examSubjects { get; set; }
                .ToListAsync();

            var result = exams.Select(e => new Examdetailsdto
            {
                examId = e.ExamID,
                ExamName = e.ExamName,
                classId = e.Class?.ClassId ?? 0,
                ClassName = e.Class?.Name ?? "N/A",
                FromDate = e.fromdate,
                ToDate = e.todate,
                Exampublished=e.ExamPublished,
                //Duration = (e.examsubjects != null && e.examsubjects.Any() && e.examsubjects.All(s => !string.IsNullOrEmpty(s.Duration)))
                //? string.Join(", ", e.examsubjects.Select(s => s.Duration))
                //: "N/A",
                SubjectCount = e.examsubjects?.Count ?? 0,
                //MaxMarks = e.examSubjects?.Sum(es => es.ExamTotalMarks ?? 0) ?? 0
            }).ToList();

            return result;
        }

        public async Task<List<SubmittedExamdetailsdto>> GetSubmittedExamOverviewBySchoolIdAsync(int schoolId)
        {
            var exams = await _context.examtimetables
                .Where(e => e.schoolId == schoolId)
                .Include(e => e.Class)
                  .ThenInclude(c => c.Divisions)
                .Include(e => e.examsubjects)
                .Include(e => e.Studentresultpublish)
                .Include(e => e.StudentResultSubmission)
                .ToListAsync();

            var result = exams.Select(e => new SubmittedExamdetailsdto
            {
                examId = e.ExamID,
                ExamName = e.ExamName,
                classId = e.Class?.ClassId ?? 0,
                ClassName = e.Class?.Name ?? "N/A",
                FromDate = e.fromdate,
                ToDate = e.todate,
                SubjectCount = e.examsubjects?.Count ?? 0,
                Divisions = e.Class?.Divisions?
        .Select(d => new DivisionInfo
        {
            DivisionId = d.DivisionId,
            Name = d.Name,
            ExamSubmission = e.StudentResultSubmission
                .Any(s => s.divisionId == d.DivisionId && s.ExamId == e.ExamID),
            Exampublished = e.Studentresultpublish
                .Any(s => s.divisionId == d.DivisionId && s.ExamId == e.ExamID)
        }).ToList() ?? new List<DivisionInfo>(),

            }).ToList();


            return result;
        }
        public async Task<ExamGroupedResponse> GetExamDetailsByIdAsync(int examId)
        {
            var exam = await _context.examtimetables
                .Include(e => e.Class)
                .Include(e => e.academicYear)
                .Include(e => e.examsubjects)
                    .ThenInclude(es => es.subjects)
                .FirstOrDefaultAsync(e => e.ExamID == examId);

            if (exam == null) return null;
            var isPublished = await _context.studentresultpublish
        .AnyAsync(p => p.ExamId == examId &&
                       p.classId == exam.Class.ClassId &&
                       p.AcademicYearId == exam.academicYear.AcademicYearId &&
                       p.IsPublished);
            return new ExamGroupedResponse
            {
                ExamName = exam.ExamName,
                classId = exam.Class.ClassId,
                ClassName = exam.Class.Name,
                IsPublished = isPublished,
                Subjects = exam.examsubjects?.Select(es => new SubjectsExamDto
                {
                    SubjectName = es.subjects?.Name ?? "N/A",
                    SubjectId = es.subjects?.SubjectId ?? 0,
                    SubjectTypeName = es.subjects?.SubjectType.ToString() ?? "N/A",
                    AcademicStageId =es.subjects?.academicstageId ?? 0,
                    ExamDate = es.ExamDate,
                    ExamStartTime = es.ExamStartTime,
                    Duration = es.Duration ?? "N/A",
                    TotalMarks = es.ExamTotalMarks,
                    MinimumMarks = es.ExamMinimumMarks
                }).ToList() ?? new List<SubjectsExamDto>()
            };
        }



        public async Task<List<GroupedResponse>> GetFilteredExamDetailsAsync(
    int schoolId,
    int academicYearId,
    int? classId,
    int? examId,
    int? subjectId,
    DateOnly? fromDate,
    DateOnly? toDate)
        {
            var query = _context.examtimetables
                .Include(e => e.Class)
                .Include(e => e.academicYear)
                .Include(e => e.examsubjects)
                    .ThenInclude(es => es.subjects)
                .AsQueryable();
            Console.WriteLine(query.ToQueryString());

            // Required filters
            query = query.Where(e => e.schoolId == schoolId && e.academicyearid == academicYearId);

            // Optional filters
            if (classId.HasValue)
                query = query.Where(e => e.classid == classId);

            if (examId.HasValue)
                query = query.Where(e => e.ExamID == examId);

            if (fromDate.HasValue || toDate.HasValue)
            {
                query = query.Where(e => e.examsubjects.Any(es =>
                    (!fromDate.HasValue || es.ExamDate >= fromDate.Value) &&
                    (!toDate.HasValue || es.ExamDate <= toDate.Value)
                ));
            }



            var exams = await query.ToListAsync();

            var responses = new List<GroupedResponse>();

            foreach (var exam in exams)
            {
                var filteredSubjects = exam.examsubjects
                  .Where(es =>
            (!subjectId.HasValue || es.SubjectId == subjectId.Value) &&
            (!fromDate.HasValue || es.ExamDate >= fromDate.Value) &&
            (!toDate.HasValue || es.ExamDate <= toDate.Value)
        )
                    .Select(es => new SubjectsExamDto
                    {
                        SubjectName = es.subjects?.Name ?? "N/A",
                        SubjectTypeName = es.subjects?.SubjectType.ToString() ?? "N/A",
                        ExamDate = es.ExamDate,
                        ExamStartTime = es.ExamStartTime,
                        Duration = es.Duration ?? "N/A",
                        TotalMarks = es.ExamTotalMarks,
                        MinimumMarks = es.ExamMinimumMarks
                    })
                    .ToList();

                if (filteredSubjects.Any())
                {
                    responses.Add(new GroupedResponse
                    {
                        ExamId = exam.ExamID,
                        ExamName = exam.ExamName,
                        classId = exam.Class?.ClassId ?? 0,
                        ClassName = exam.Class?.Name ?? "N/A",
                        FromDate = exam.fromdate,
                        ToDate = exam.todate,
                        Subjects = filteredSubjects
                    });
                }
            }

            return responses;
        }





        public async Task<ExamTimeTable> GetExamsAsync()
        {
            var exam = await _context.examtimetables.Include(ec => ec.Class)
                 .Include(et => et.examsubjects)
                 .ThenInclude(es => es.subjects)




                 .FirstOrDefaultAsync();
            return exam;
        }

        public async Task<List<ExamTimeTable>> GetExamsAsync2(List<int> examIds)
        {
            var exams = await _context.examtimetables
                 .Where(et => examIds.Contains(et.ExamID)) // Fetch all exams for the student
                 .Include(et => et.examsubjects)
                 .ThenInclude(es => es.subjects)
                 .ToListAsync();

            Console.WriteLine($"Fetched ExamIDs: {string.Join(", ", exams.Select(e => e.ExamID))}, Total ExamSubjects: {exams.Sum(e => e.examsubjects.Count)}");

            return exams;
        }
        public async Task<List<Examsubjects>> GetExamSubjectsByDateRangeAsync(DateOnly startDate, DateOnly endDate, int? studentId = null)
        {
            var query = _context.examsubjects
       .Include(es => es.examtimetable)
           .ThenInclude(et => et.Class)
           .ThenInclude(c => c.Students)
       .Include(es => es.subjects)



       .Where(es =>
           es.ExamDate >= startDate &&
           es.ExamDate <= endDate
          );

            if (studentId.HasValue)
            {
                query = query.Where(es => es.examtimetable.Class.Students.Any(s => s.StudentId == studentId.Value));
            }

            return await query.ToListAsync();
        }


        public async Task<List<Examsubjects>> GetExamSubjectsByClassAsync(int classId)
        {
            return await _context.examtimetables
       .Where(et => et.classid == classId&&et.ExamPublished==true)
       .SelectMany(et => et.examsubjects)
       .Include(es => es.subjects)
        .Include(es => es.examtimetable)
       .ToListAsync();
        }

        public async Task<ExamTimeTable> PublishExamTimeTableAsync(int examId)
        {
            var exam = await _context.examtimetables
                                     .FirstOrDefaultAsync(e => e.ExamID == examId);

            if (exam == null)
            {
                throw new KeyNotFoundException($"ExamID {examId} not found.");
            }

            if (exam.ExamPublished)
            {
                throw new InvalidOperationException($"ExamID {examId} already published.");
            }

            exam.ExamPublished = true;

            await _context.SaveChangesAsync();

            return exam;
        }

        public async Task<ExamTimeTable> UpdateExamAsync(int examId, CreateExam dto)
        {
            var exam = await _context.examtimetables
                .Include(e => e.school)
                .Include(e => e.Class)
                .Include(e => e.academicYear)
                .FirstOrDefaultAsync(e => e.ExamID == examId);

            if (exam == null)
                throw new KeyNotFoundException($"ExamID {examId} not found.");

            // Validate related entities
            var school = await _context.Schools.FindAsync(dto.SchoolId);
            if (school == null)
                throw new KeyNotFoundException("Invalid SchoolId");

            var classObj = await _context.Classes.FindAsync(dto.ClassId);
            if (classObj == null)
                throw new KeyNotFoundException("Invalid ClassId");

            var academicYear = await _context.AcademicYear.FindAsync(dto.AcademicYearId);
            if (academicYear == null)
                throw new KeyNotFoundException("Invalid AcademicYearId");

            var today = DateOnly.FromDateTime(DateTime.Today);
            if (dto.FromDate < today || dto.ToDate < today)
                throw new ArgumentException("Exam dates cannot be in the past.");

            if (dto.ToDate < dto.FromDate)
                throw new ArgumentException("ToDate cannot be before FromDate.");
           
            if (dto.FromDate < academicYear.StartDate || dto.FromDate > academicYear.EndDate)
                throw new ArgumentException($"FromDate must fall within the academic year ({academicYear.StartDate:dd-MM-yyyy} to {academicYear.EndDate:yyyy-MM-dd}).");

            if (dto.ToDate < academicYear.StartDate || dto.ToDate > academicYear.EndDate)
                throw new ArgumentException($"ToDate must fall within the academic year ({academicYear.StartDate:dd-MM-yyyy} to {academicYear.EndDate:yyyy-MM-dd}).");

            // ✅ Subject-level validation
            var addedSubjectIds = new HashSet<int>();
            foreach (var subjectDto in dto.ExamSubjects)
            {
                if (!addedSubjectIds.Add(subjectDto.SubjectId))
                    throw new ArgumentException($"Duplicate  subject is not allowed.");

                // ✅ FIX: Add missing exam date range validation
                if (subjectDto.ExamDate < dto.FromDate || subjectDto.ExamDate > dto.ToDate)
                    throw new ArgumentException($"ExamDate {subjectDto.ExamDate:dd-MM-yyyy} for SubjectId {subjectDto.SubjectId} must be between FromDate {dto.FromDate:yyyy-MM-dd} and ToDate {dto.ToDate:yyyy-MM-dd}");

                if (!TimeSpan.TryParseExact(subjectDto.Duration, "hh\\:mm", null, out var duration))
                    throw new ArgumentException($"Invalid duration format for SubjectId {subjectDto.SubjectId}. Expected HH:mm.");

                if (duration.TotalHours > 8)
                    throw new ArgumentException($"Duration {duration.TotalHours} hours for SubjectId {subjectDto.SubjectId} exceeds 8-hour limit.");

                if (subjectDto.ExamMinimumMarks > subjectDto.ExamTotalMarks)
                    throw new ArgumentException($"Minimum marks ({subjectDto.ExamMinimumMarks}) cannot be greater than total marks ({subjectDto.ExamTotalMarks}) for SubjectId {subjectDto.SubjectId}.");
            }
            string[] timeFormats = { "hh:mm tt", "HH:mm" }; // allow both 12h and 24h formats

            foreach (var group in dto.ExamSubjects.GroupBy(e => e.ExamDate))
            {
                var subjectsOnSameDay = group.ToList();

                for (int i = 0; i < subjectsOnSameDay.Count; i++)
                {
                    var current = subjectsOnSameDay[i];

                    if (!DateTime.TryParseExact(current.ExamStartTime, timeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var startDateTime1))
                        throw new ArgumentException($"Invalid ExamStartTime format for SubjectId {current.SubjectId}. Expected HH:mm or hh:mm tt.");

                    if (!TimeSpan.TryParseExact(current.Duration, "hh\\:mm", null, out var duration1))
                        throw new ArgumentException($"Invalid duration format for SubjectId {current.SubjectId}. Expected HH:mm.");

                    var startTime1 = startDateTime1.TimeOfDay;
                    var endTime1 = startTime1 + duration1;

                    for (int j = i + 1; j < subjectsOnSameDay.Count; j++)
                    {
                        var other = subjectsOnSameDay[j];

                        if (!DateTime.TryParseExact(other.ExamStartTime, timeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var startDateTime2))
                            throw new ArgumentException($"Invalid ExamStartTime format for SubjectId {other.SubjectId}. Expected HH:mm or hh:mm tt.");

                        if (!TimeSpan.TryParseExact(other.Duration, "hh\\:mm", null, out var duration2))
                            throw new ArgumentException($"Invalid duration format for SubjectId {other.SubjectId}. Expected HH:mm.");

                        var startTime2 = startDateTime2.TimeOfDay;
                        var endTime2 = startTime2 + duration2;

                        bool isOverlapping = startTime1 < endTime2 && startTime2 < endTime1;
                        if (isOverlapping)
                            throw new ArgumentException($"More than one exam cannot be scheduled at the same date and time: {current.ExamDate:yyyy-MM-dd} {current.ExamStartTime}.");
                    }
                }
            }

            // Check at least one subject has exam on FromDate and ToDate
            bool hasFromDate = dto.ExamSubjects.Any(s => s.ExamDate == dto.FromDate);
            bool hasToDate = dto.ExamSubjects.Any(s => s.ExamDate == dto.ToDate);

            if (!hasFromDate)
                throw new ArgumentException($"At least one subject must have an exam on the FromDate: {dto.FromDate:dd-MM-yyyy}");

            if (!hasToDate)
                throw new ArgumentException($"At least one subject must have an exam on the ToDate: {dto.ToDate:dd-MM-yyyy}");


            // Update Exam Info
            exam.ExamName = dto.ExamName;
            exam.schoolId = dto.SchoolId;
            exam.academicyearid = dto.AcademicYearId;
            exam.classid = dto.ClassId;
            exam.fromdate = dto.FromDate;
            exam.todate = dto.ToDate;

            // Step 1: Remove deleted subjects
            var existingSubjects = await _context.examsubjects
                .Where(s => s.examId == examId)
                .ToListAsync();

            var dtoSubjectIds = dto.ExamSubjects.Select(s => s.SubjectId).ToHashSet();
            var subjectsToRemove = existingSubjects
                .Where(s => !dtoSubjectIds.Contains(s.SubjectId))
                .ToList();

            _context.examsubjects.RemoveRange(subjectsToRemove);

            // Step 2: Add/update subjects
            foreach (var subjectDto in dto.ExamSubjects)
            {
                var existingSubject = existingSubjects
                    .FirstOrDefault(s => s.SubjectId == subjectDto.SubjectId);

                if (existingSubject != null)
                {
                    existingSubject.ExamDate = subjectDto.ExamDate;
                    existingSubject.ExamStartTime = subjectDto.ExamStartTime;
                    existingSubject.Duration = subjectDto.Duration;
                    existingSubject.ExamTotalMarks = subjectDto.ExamTotalMarks;
                    existingSubject.ExamMinimumMarks = subjectDto.ExamMinimumMarks;
                }
                else
                {
                    var newSubject = new Examsubjects
                    {
                        ExamDate = subjectDto.ExamDate,
                        ExamStartTime = subjectDto.ExamStartTime,
                        Duration = subjectDto.Duration,
                        ExamTotalMarks = subjectDto.ExamTotalMarks,
                        ExamMinimumMarks = subjectDto.ExamMinimumMarks,
                        SubjectId = subjectDto.SubjectId,
                        examId = examId
                    };
                    _context.examsubjects.Add(newSubject);
                }
            }

            await _context.SaveChangesAsync();
            return exam;
        }



    }
}
//        public async Task<List<Examsubjects>> AddExamSubjectsAsync(AddExamSubjectDTO addExamSubjectsDto)
//        {
//            if (!await ValidateExamSchedule(addExamSubjectsDto))
//            {
//                throw new InvalidOperationException("Exam schedule validation failed.");
//            }

//            var exam = await _context.examtimetables
//                .Include(e => e.ExamClasses)
//                .Include(e => e.examsubjects)
//                .FirstOrDefaultAsync(e => e.ExamID == addExamSubjectsDto.ExamId);

//            if (exam == null)
//                throw new KeyNotFoundException("Exam not found.");

//            var academicYear = await _context.AcademicYear
//                .FirstOrDefaultAsync(ay => ay.AcademicYearId == addExamSubjectsDto.academicyearId);

//            if (academicYear == null)
//                throw new KeyNotFoundException("Academic year not found.");

//            var newExamSubjects = new List<Examsubjects>();

//            foreach (var classDetail in addExamSubjectsDto.Classes)
//            {
//                if (!exam.ExamClasses.Any(ec => ec.ClassId == classDetail.ClassId))
//                    throw new KeyNotFoundException($"Class with ID {classDetail.ClassId} is not associated with the given exam.");

//                **Create a new ExamClassSchedule for every request**
//               var newSchedule = new ExamClassSchedule
//               {
//                   ExamId = addExamSubjectsDto.ExamId,
//                   ClassId = classDetail.ClassId,
//                   AcademicYearId = addExamSubjectsDto.academicyearId,
//                   StartDate = DateOnly.MaxValue, // Placeholder
//                   EndDate = DateOnly.MinValue,   // Placeholder
//                   IsPublished = false
//               };

//                DateOnly minExamDate = DateOnly.MaxValue;
//                DateOnly maxExamDate = DateOnly.MinValue;

//                foreach (var subjectDto in classDetail.Subjects)
//                    {
//                        if (subjectDto.ExamDate < academicYear.StartDate || subjectDto.ExamDate > academicYear.EndDate)
//                        {
//                            throw new KeyNotFoundException($"Exam date is outside the academic year range {academicYear.StartDate:yyyy-MM-dd} to {academicYear.EndDate:yyyy-MM-dd}.");
//                        }

//                        var conflictingSubjects = await _context.examsubjects
//                            .AnyAsync(es => es.ExamDate == subjectDto.ExamDate &&
//                                            es.ExamStartTime == subjectDto.ExamStartTime &&
//                                            es.SubjectId == subjectDto.SubjectId &&
//                                            es.examId != addExamSubjectsDto.ExamId);

//                        if (conflictingSubjects)
//                            throw new KeyNotFoundException($"An Exam is already scheduled on {subjectDto.ExamDate:yyyy-MM-dd} from {subjectDto.ExamStartTime} for Subject ID {subjectDto.SubjectId}.");

//                        var examSubject = new Examsubjects
//                        {
//                            examId = addExamSubjectsDto.ExamId,
//                            academicyearId = addExamSubjectsDto.academicyearId,
//                            classId = classDetail.ClassId,
//                            SubjectId = subjectDto.SubjectId,
//                            ExamDate = subjectDto.ExamDate,
//                            ExamStartTime = subjectDto.ExamStartTime,
//                            Duration = subjectDto.TotalDuration,
//                            ExamTotalMarks = subjectDto.ExamTotalMarks
//                        };

//                        Track min/ max dates
//                    if (subjectDto.ExamDate < minExamDate)
//                            minExamDate = subjectDto.ExamDate;
//                        if (subjectDto.ExamDate > maxExamDate)
//                            maxExamDate = subjectDto.ExamDate;

//                        newExamSubjects.Add(examSubject);
//                    }

//                Set actual StartDate & EndDate
//                newSchedule.StartDate = minExamDate;
//                newSchedule.EndDate = maxExamDate;

//                Save ExamClassSchedule
//                await _context.ExamClassSchedules.AddAsync(newSchedule);
//                await _context.SaveChangesAsync();

//                Assign new ExamClassScheduleId to ExamSubjects
//                foreach (var examSubject in newExamSubjects.Where(es => es.classId == classDetail.ClassId))
//                {
//                    examSubject.ExamClassScheduleId = newSchedule.ExamClassScheduleId;
//                }
//            }

//            await _context.examsubjects.AddRangeAsync(newExamSubjects);
//            await _context.SaveChangesAsync();

//            return newExamSubjects;
//        }
//        public async Task<bool> ValidateExamSchedule(AddExamSubjectDTO addExamSubjectDto)
//        {
//            foreach (var classDetail in addExamSubjectDto.Classes)
//            {
//                var examsOnSameDate = classDetail.Subjects
//                    .GroupBy(x => x.ExamDate)
//                    .Where(g => g.Count() > 1); // Find subjects scheduled on the same date

//                foreach (var group in examsOnSameDate)
//                {
//                    var subjects = group.ToList();

//                    for (int i = 0; i < subjects.Count; i++)
//                    {
//                        var currentExam = subjects[i];
//                        var currentStartTime = ParseTime(currentExam.ExamStartTime);
//                        var currentEndTime = currentStartTime.Add(ParseDuration(currentExam.TotalDuration));

//                        for (int j = i + 1; j < subjects.Count; j++)
//                        {
//                            var nextExam = subjects[j];
//                            var nextStartTime = ParseTime(nextExam.ExamStartTime);

//                            if (nextStartTime < currentEndTime)
//                            {
//                                Time overlap detected
//                                throw new InvalidOperationException(
//                                    $"Exam time conflict: Subject {currentExam.SubjectId} ends at {currentEndTime} and overlaps with Subject {nextExam.SubjectId} starting at {nextStartTime}.");
//                            }
//                        }
//                    }
//                }
//            }
//            return true;
//        }

//        Helper method to parse time from string
//        private TimeSpan ParseTime(string time)
//        {
//            if (DateTime.TryParseExact(time, "h:mmtt", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedTime))
//            {
//                return parsedTime.TimeOfDay;
//            }
//            throw new FormatException("Invalid time format. Use hh:mm AM/PM.");
//        }

//        Helper method to parse duration from string (e.g., "2 hours")
//        private TimeSpan ParseDuration(string duration)
//        {
//            var match = Regex.Match(duration, @"(?<value>\d+)\s*(?<unit>hours?|minutes?)");
//            if (match.Success)
//            {
//                var value = int.Parse(match.Groups["value"].Value);
//                var unit = match.Groups["unit"].Value.ToLower();

//                return unit.Contains("hour") ? TimeSpan.FromHours(value) : TimeSpan.FromMinutes(value);
//            }
//            throw new FormatException("Invalid duration format. Use 'X hours' or 'X minutes'.");
//        }


//        public async Task<Studentexamtabledto> GetStudentExamTimetableAsync(int studentId, int schoolId, int? examTypeId)
//        {
//            var student = await _context.Students
//                .Include(s => s.Class)
//                .FirstOrDefaultAsync(s => s.StudentId == studentId && s.SchoolId == schoolId);

//            if (student is null) throw new KeyNotFoundException("Student details not found");

//            var query = _context.examtimetables

//                                 .Include(e => e.examsubjects)
//                                     .ThenInclude(es => es.subjects)
//                                 .Where(e => e.ExamClasses.Any(c => c.ClassId == student.ClassId));

//            if (examTypeId.HasValue)
//            {
//                query = query.Where(e => e.ExamID == examTypeId);
//            }

//            var exams = await query.ToListAsync();

//            var timetable = new Studentexamtabledto
//            {
//                StudentId = studentId,
//                StudentName = student.FirstName,
//                ClassName = student.Class.Name,
//                Exams = exams.Select(e => new Examdetailsdto
//                {
//                    ExamID = e.ExamID,
//                    ExamName = e.ExamName,
//                    Subjects = e.examsubjects.Select(es => new SubjectsExamDto
//                    {
//                        SubjectName = es.subjects.Name,
//                        ExamDate = es.ExamDate,
//                        ExamStartTime = es.ExamStartTime,
//                        ExamEndTime = es.ExamStartTime,
//                        TotalDuration = es.Duration,
//                        ExamTotalMarks = es.ExamTotalMarks
//                    }).ToList()
//                }).ToList()
//            };

//            return timetable;
//        }




//        public async Task<List<ExamTimeTable>> GetExamByClassAndDivisionAsync(int classId, int schoolId, int academicYearId)

//        {
//            var cls = await _classes.GetClassByIdAsync(classId);
//            if (cls == null)
//            {
//                throw new KeyNotFoundException($"Class with ID {classId} not found.");
//            }
//            School? school = await _context.Schools.FindAsync(schoolId);
//            if (school == null) throw new KeyNotFoundException("School Not found");

/// /AcademicYear? academic = await _context.AcademicYear.FindAsync(academicYearId);
//            if (academic == null) throw new KeyNotFoundException("Academic year Not found");
//            Fetch all users with the 'Admin' role
//           var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");

//            Get the IDs of the users with the 'Admin' role
//           var adminUserIds = adminUsers.Select(admin => admin.Id).ToList();

//            Fetch only exams created by admin users for the given class and division
//           var examdet = await _context.examtimetables
//    .Include(e => e.ExamClasses)
//         .ThenInclude(ec => ec.Class) // Include class details
//     .Include(e => e.examsubjects.Where(es => es.classId == classId)) // Filter subjects by classId
//         .ThenInclude(es => es.subjects) // Include subject details
//     .Where(e => e.ExamClasses.Any(ec => ec.ClassId == classId) // Filter exams by classId
//         && e.examsubjects.Any(es => es.academicyearId == academicYearId) // Filter by academic year
//         && e.schoolId == schoolId // Filter by schoolId
//         && adminUserIds.Contains(e.createdbyid)) // Filter by admin-created exams
//     .ToListAsync();


//            return examdet;
//        }


//        public async Task<ExamTimeTable> UpdateExamTimetableAsync(int examId, UpdateExam updateExamDto)
//        {
//            Validate classId list
//            if (updateExamDto.classId == null || !updateExamDto.classId.Any())
//            {
//                throw new KeyNotFoundException("Class not found.");
//            }


//            Retrieve the existing exam timetable
//           var existingExams = await _context.examtimetables
//    .Include(e => e.ExamClasses)
//        .ThenInclude(ec => ec.Class) // Include Class navigation property

//    .FirstOrDefaultAsync(et =>
//        et.ExamID == examId &&
//        et.ExamClasses.Any(ec => updateExamDto.classId.Contains(ec.ClassId))
//      );

//            if (existingExams == null)
//            {
//                throw new KeyNotFoundException($"Exam timetable with ID {examId} not found.");
//            }

//            Update exam timetable properties
//            existingExams.ExamName = updateExamDto.ExamName;

//            Update classes
//            var newclassIds = updateExamDto.classId.ToList();
//            var existingclassIds = existingExams.ExamClasses?.Select(ed => ed.ClassId).ToList() ?? new List<int>();

//            var divisionsToRemove = existingExams.ExamClasses?
//                .Where(ed => !newclassIds.Contains(ed.ClassId))
//                .ToList() ?? new List<examclass>();

//            foreach (var classToRemove in divisionsToRemove)
//            {
//                existingExams.ExamClasses.Remove(classToRemove);
//            }

//            foreach (var classId in newclassIds)
//            {
//                if (!existingclassIds.Contains(classId))
//                {
//                    var classes = await _classes.GetClassByIdAsync(classId); // Ensure this returns the full class object
//                    if (classes == null)
//                    {
//                        throw new KeyNotFoundException($"Class with ID {classId} not found.");
//                    }

//                    existingExams.ExamClasses.Add(new examclass
//                    {
//                        ClassId = classId,
//                        Class = classes, // Ensure Class is set
//                    });
//                }
//            }
//            Save changes to the database
//            _context.examtimetables.Update(existingExams);
//            await _context.SaveChangesAsync();

//            return existingExams;
//        }


//        public async Task<examclassdto> GetExamDetailsAsync(int examId, int classId, int academicYearId)
//        {
//            var subjectDetails = await _context.examsubjects
//       .Where(es => es.examId == examId && es.classId == classId && es.academicyearId == academicYearId)
//       .Select(es => new SubjectDetailsDTOexam
//       {
//           ExamDate = es.ExamDate,
//           ExamStartTime = es.ExamStartTime,
//           Duration = es.Duration,
//           ExamTotalMarks = es.ExamTotalMarks,
//           SubjectName = es.subjects.Name
//       })
//       .ToListAsync();

//            return new examclassdto
//            {
//                Subjects = subjectDetails
//            };
//        }

//         2. Update ExamSubjects
//        public async Task<List<UpdatedSubjectDetailsDTO>> UpdateclassExamTimetableAsync(int classId, int examId, List<updatesubjectrow> subjectDetails)
//        {
//            Fetch Academic Year and ExamClassSchedule ID
//            var existingExam = await _context.examsubjects
//                .Where(e => e.examId == examId && e.classId == classId)
//                .Select(e => new { e.academicyearId, e.ExamClassScheduleId })
//                .FirstOrDefaultAsync();

//            if (existingExam == null || existingExam.academicyearId == null)
//            {
//                throw new KeyNotFoundException("Exam not scheduled for this class or Academic Year is missing.");
//            }

//            var examClassSchedule = await _context.ExamClassSchedules
//                .FirstOrDefaultAsync(s => s.ExamId == examId && s.ClassId == classId);

//            if (examClassSchedule == null)
//            {
//                throw new KeyNotFoundException("ExamClassSchedule record does not exist.");
//            }

//            List<UpdatedSubjectDetailsDTO> updatedSubjects = new();
//            List<Examsubjects> newSubjects = new();
//            DateOnly minExamDate = DateOnly.MaxValue, maxExamDate = DateOnly.MinValue;

//            foreach (var subject in subjectDetails)
//            {
//                if (subject.RowId > 0)  // Updating existing subject
//                {
//                    var existingSubject = await _context.examsubjects
//                        .FirstOrDefaultAsync(es => es.Id == subject.RowId && es.examId == examId && es.classId == classId);

//                    if (existingSubject != null)
//                    {
//                        existingSubject.ExamDate = subject.ExamDate;
//                        existingSubject.ExamStartTime = subject.ExamStartTime;
//                        existingSubject.Duration = subject.Duration;
//                        existingSubject.ExamTotalMarks = subject.ExamTotalMarks;
//                        existingSubject.SubjectId = subject.SubjectId;

//                        updatedSubjects.Add(new UpdatedSubjectDetailsDTO
//                        {
//                            RowId = existingSubject.Id,
//                            SubjectId = existingSubject.SubjectId,
//                            ExamDate = existingSubject.ExamDate,
//                            ExamStartTime = existingSubject.ExamStartTime,
//                            Duration = existingSubject.Duration,
//                            ExamTotalMarks = existingSubject.ExamTotalMarks
//                        });
//                    }
//                }
//                else  // Adding new subject
//                {
//                    var newSubject = new Examsubjects
//                    {
//                        examId = examId,
//                        classId = classId,
//                        ExamDate = subject.ExamDate,
//                        ExamStartTime = subject.ExamStartTime,
//                        Duration = subject.Duration,
//                        ExamTotalMarks = subject.ExamTotalMarks,
//                        SubjectId = subject.SubjectId,
//                        academicyearId = existingExam.academicyearId,
//                        ExamClassScheduleId = existingExam.ExamClassScheduleId
//                    };

//                    newSubjects.Add(newSubject);
//                }

//                Update min/ max dates based on both existing and new subjects
//                if (subject.ExamDate < minExamDate) minExamDate = subject.ExamDate;
//                if (subject.ExamDate > maxExamDate) maxExamDate = subject.ExamDate;
//            }

//            if (newSubjects.Any())
//            {
//                await _context.examsubjects.AddRangeAsync(newSubjects);
//            }

//            Update ExamClassSchedule StartDate & EndDate
//            if (minExamDate != DateOnly.MaxValue && maxExamDate != DateOnly.MinValue)
//            {
//                examClassSchedule.StartDate = minExamDate;
//                examClassSchedule.EndDate = maxExamDate;
//            }

//            await _context.SaveChangesAsync();

//            return updatedSubjects;
//        }
//        public async Task<List<ExamTimeTable>> GetAllExamsAsync(string adminId, int schoolId)
//        {
//            Fetch the user by userId using UserManager
//           var user = await _userManager.FindByIdAsync(adminId);

//            Check if the user exists
//            if (user == null)
//            {
//                throw new KeyNotFoundException($"User with ID {adminId} not found.");
//            }

//            Check if the user has an admin role
//           var isAdmin = await _userManager.IsInRoleAsync(user, "Admin"); // Replace "Admin" with the actual admin role name
//            if (!isAdmin)
//            {
//                throw new KeyNotFoundException($"User with ID {adminId} is not an admin.");
//            }

//            Fetch the exams created by the admin
//           var allexams = await _context.examtimetables.Include(ec => ec.ExamClasses).ThenInclude(c => c.Class)
//             Include academic year details
//            .ThenInclude(ay => ay.School)
//                .Where(e => e.createdbyid == adminId && e.school.Id == schoolId) // Fetch exams created by the admin
//                .ToListAsync();

//            If no exams are found for the admin, throw a KeyNotFoundException
//            if (allexams == null || !allexams.Any())
//                {
//                    throw new KeyNotFoundException($"No exams found for admin with ID {adminId}.");
//                }

//            return allexams;
//        }
//        public async Task<ExamPublishResponse> PublishExamAsync(int classId, int examId, List<int> rowIds)
//        {
//            // Validate if the class and exam exist
//            var exam = await _context.examtimetables
//                .Include(e => e.ExamClasses)
//                .FirstOrDefaultAsync(e => e.ExamID == examId);

//            if (exam == null)
//                throw new KeyNotFoundException("Exam not found.");

//            var classExists = exam.ExamClasses.Any(ec => ec.ClassId == classId);
//            if (!classExists)
//                throw new KeyNotFoundException($"Class with ID {classId} is not associated with the given exam.");

//            // Retrieve the examsubjects to be published
//            var subjectsToPublish = await _context.examsubjects
//                .Where(es => rowIds.Contains(es.Id) && es.examId == examId && es.classId == classId)
//                .ToListAsync();

//            if (subjectsToPublish.Count == 0)
//                throw new KeyNotFoundException("No subjects found to publish for the given class and exam.");
//            // Check if any of the subjects are already published
//            bool alreadyPublished = subjectsToPublish.Any(es => es.publishExam == Examsubjects.Publish.Published);

//            if (alreadyPublished)
//            {
//                // If any subject is already published, throw an exception or return an error response
//                throw new KeyNotFoundException("Exams are already published.");
//            }

//            // Update the publish status
//            foreach (var subject in subjectsToPublish)
//            {
//                subject.publishExam = Examsubjects.Publish.Published; // Set to published (1)
//            }

//            // Save the changes to the database
//            await _context.SaveChangesAsync();

//            // Fetch the updated subjects with class and exam details
//            var updatedSubjects = await _context.examsubjects
//                .Where(es => rowIds.Contains(es.Id) && es.examId == examId && es.classId == classId)
//                .Include(es => es.subjects)
//                .Include(es => es.classes)
//                .ToListAsync();

//            var classDetails = exam.ExamClasses
//                .Where(ec => ec.ClassId == classId)
//                .Select(ec => new ClassDetailsDTO
//                {
//                    ClassId = ec.ClassId,
//                    ClassName = ec.Class.Name,
//                    Subjects = updatedSubjects.Select(es => new examSubjectDetailsDTO
//                    {
//                        SubjectId = es.SubjectId,
//                        SubjectName = es.subjects.Name,
//                        ExamDate = es.ExamDate,
//                        ExamStartTime = es.ExamStartTime,
//                        Duration = es.Duration,
//                        ExamTotalMarks = es.ExamTotalMarks ?? 0,
//                        PublishExam = (int)es.publishExam // Return the enum value (0 or 1)
//                    }).ToList()
//                }).ToList();

//            return new ExamPublishResponse
//            {
//                Message = "Exam published successfully.",
//                ClassDetails = classDetails
//            };
//        }


//        //   public async Task<List<ExamTimeTable>> GetAdminCreatedExamsForTeacherAsync(string teacherId, int academicyearId, int schoolId)
//           {
//               // Check if the requesting user is a valid teacher
//               var teacher = await _userManager.FindByIdAsync(teacherId);
//               if (teacher == null)
//               {
//                   throw new KeyNotFoundException($"Teacher  not found.");
//}

//// Check if the teacher is assigned to the specified school
//var teacherSchool = await _context.Teacher
//    .Where(t => t.Id == teacherId && t.SchoolId == schoolId)
//    .FirstOrDefaultAsync();

//if (teacherSchool == null)
//{
//    throw new KeyNotFoundException($"Teacher  does not belong to the school.");
//}
//// Check if the teacher is assigned as a class teacher
//var classTeacherAssignment = await _context.Assignteachers
//    .FirstOrDefaultAsync(a => a.teacher_id == teacherId);

//int? assignedClassId = null;
//int? assignedDivisionId = null;

//if (classTeacherAssignment != null)
//{
//    assignedClassId = classTeacherAssignment.class_id;
//    assignedDivisionId = classTeacherAssignment.div_id;
//}

//// Fetch the teacher's classes along with their divisions
//var teacherClasses = await _context.classtimetables
//    .Where(t => t.teacherId == teacherId)
//    .Select(t => new
//    {
//        t.classId,
//        t.divisionId
//    })
//    .ToListAsync();

//// Fetch all users with the 'Admin' role
//var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");
//if (!adminUsers.Any())
//{
//    throw new KeyNotFoundException("No users found with the Admin role.");
//}

//var adminUserIds = adminUsers.Select(admin => admin.Id).ToList();

//// Extract class IDs into a list
//var teacherClassIds = teacherClasses.Select(tc => tc.classId).Distinct().ToList();

//// Fetch admin-created exam timetables for the teacher's classes
//var adminExams = await _context.examtimetables
//.Include(et => et.ExamClasses)
//.ThenInclude(ec => ec.Class)
//.Include(e => e.AcademicYear)
//.ThenInclude(ay => ay.School)
//.Include(e => e.examsubjects)
//.ThenInclude(es => es.subjects)
//.Where(e => adminUserIds.Contains(e.createdbyid) &&
//     e.ExamClasses.Any(ec => teacherClassIds.Contains(ec.Class.ClassId)))
//.ToListAsync();


            //List<ExamTimeTable> otherTeacherExams = new List<ExamTimeTable>();
//if (classTeacherAssignment != null)
//{
//    otherTeacherExams = await _context.examtimetables
//        .Include(et => et.ExamClasses)
//        .ThenInclude(ec => ec.Class).Include(a => a.AcademicYear)
//        .Where(e => e.ExamClasses.Any(ec => ec.Class.ClassId == assignedClassId) &&
//                    !adminUserIds.Contains(e.createdbyid)) // Exclude admin-created exams
//        .ToListAsync();
//}

//            // Combine both lists (admin exams and other teacher exams)
//            var combinedExams = adminExams.Concat(otherTeacherExams).ToList();

//            return combinedExams;
//           }

//           public async Task<bool> UpdateAdmitCardStatusAsync(int examId, bool isGenerateAdmitCard)
//{
//    var exam = await _context.examtimetables.FindAsync(examId);

//    if (exam == null)
//    {
//        throw new KeyNotFoundException("Exam not found");
//    }

//    exam.IsGenerateAdmitCard = isGenerateAdmitCard;

//    _context.examtimetables.Update(exam);
//    await _context.SaveChangesAsync();

//    return true;
//}
//public async Task<List<ExamTimeTable>> GetAllWithAdmitCardGeneratedAsync()
//{
//    return await _context.examtimetables
//                         .Where(e => e.IsGenerateAdmitCard == true)
//                         .Include(et => et.examsubjects)
//        .ThenInclude(es => es.subjects)
//        //.Include(et => et.examdivisions)
//        .Include(ec => ec.ExamClasses).ThenInclude(ec => ec.Class)

//                         .ToListAsync();
//}



//public async Task<List<ExamTimeTable>> GetExamsWithResultsAsync()
//{
//    return await _context.examtimetables
//        .Include(e => e.Results)
//        .Include(et => et.examsubjects)
//        .ThenInclude(es => es.subjects)
//        //.Include(et => et.examdivisions)
//        .Include(ec => ec.ExamClasses).ThenInclude(ec => ec.Class)

//        .Where(e => e.Results != null && e.Results.Any()) // Filter where Results is not empty
//        .ToListAsync();
//}
//public async Task<List<ExamTimeTable>> GetAsync(int studentId, int academicyearId, int schoolId)
//{
//    // Fetch the student with their class and division
//    var student = await _context.Students
//        .Include(s => s.Class)
/// .Include(s => s.Division)
//        .FirstOrDefaultAsync(s => s.StudentId == studentId);

//    if (student == null)
//    {
//        return null; // or handle as appropriate (e.g., throw an exception)
//    }

//    // Fetch the exam timetable for the student's class and division
//    var examTimetable = await _context.examtimetables
//        .Include(et => et.ExamClasses)
//            .ThenInclude(ec => ec.Class)
//        .Include(et => et.examsubjects)
//            .ThenInclude(es => es.subjects)
//        .Where(e =>
//            e.ExamClasses.Any(ec => ec.ClassId == student.ClassId) &&
//            e.AcademicYear.AcademicYearId == academicyearId && e.school.Id == schoolId) // Fix the comparison
//        .ToListAsync();

//    return examTimetable;
//}


//public async Task<List<ExamTimeTable>> createexamsAsyncbyteacher(teachercreateexamdto createexamdto)
//{
//    var exam_assign = await _userManager.FindByIdAsync(createexamdto.createdbyid);
//    if (exam_assign == null)
//    {
//        throw new KeyNotFoundException($"user with ID {createexamdto.createdbyid} not found.");
//    }
//    var academicYear = await _context.AcademicYear
//.FirstOrDefaultAsync(a => a.AcademicYearId == createexamdto.academicyearId);

//    if (academicYear == null)
//    {
//        throw new KeyNotFoundException($"Academic year with ID {createexamdto.academicyearId} not found.");
//    }
//    // List to hold the exam timetable entries
//    var examTimetables = new List<ExamTimeTable>();
//    // Check for existing exams for the class and division on the same date and time
//    foreach (var divisionId in createexamdto.DivisionId)
//    {
//        foreach (var subject in createexamdto.Subjects)
//        {
//            if (subject.ExamDate < academicYear.StartDate || subject.ExamDate > academicYear.EndDate)
//            {
//                throw new KeyNotFoundException(
//                    $"Exam date {subject.ExamDate:yyyy-MM-dd} for subject ID {subject.SubjectId} is outside the academic year range ({academicYear.StartDate:yyyy-MM-dd} to {academicYear.EndDate:yyyy-MM-dd}).");
//            }// Parse subject start and end times to DateTime outside the query
//            DateTime startTime = DateTime.ParseExact(subject.ExamStartTime, "hh:mm tt", null);
//            DateTime endTime = DateTime.ParseExact(subject.ExamEndTime, "hh:mm tt", null);

//            if (startTime >= endTime)
//            {
//                throw new KeyNotFoundException($"Exam start time {subject.ExamStartTime} cannot be later than or equal to end time {subject.ExamEndTime}.");
//            }
//            // Calculate duration
//            TimeSpan duration = endTime - startTime;

//            // Convert duration to hours and minutes
//            int hours = duration.Hours;
//            int minutes = duration.Minutes;

//            // Construct expected duration string
//            string expectedDuration = minutes > 0 ? $"{hours} hours {minutes} minutes" : $"{hours} hours";

//            // Validate the provided TotalDuratio
//            if (subject.TotalDuration.ToLower() != expectedDuration.ToLower())
//            {
//                throw new KeyNotFoundException($"Invalid total duration .");
//            }
//            if (subject.ExamMinimumMarks >= subject.ExamTotalMarks)
//            {
//                throw new KeyNotFoundException($"Exam Minimum Marks  for subject must be less than Total Marks .");
//            }
//            var subjectStartTime = DateTime.Parse(subject.ExamStartTime);
//            var subjectEndTime = DateTime.Parse(subject.ExamEndTime);

//            // Fetch the exams from the database that match the class and division criteria
//            var existingExams = await _context.examtimetables
//.Include(e => e.ExamClasses)
//.Include(a => a.AcademicYear).Include(e => e.ExamCategory)
//.Include(e => e.examsubjects)
//.Where(e => e.academicyearId == createexamdto.academicyearId)
//.ToListAsync();

//            if (existingExams == null)
//            {
//                throw new KeyNotFoundException("No exams found for the specified academic year.");
//            }

//            var conflictingExams = existingExams
//                .Where(e => e.ExamClasses != null && e.ExamClasses.Any(ec => createexamdto.classId.Contains(ec.ClassId)) &&
//                            e.examsubjects != null && e.examsubjects.Any(s =>
//                                s.ExamDate == subject.ExamDate &&
//                                ((DateTime.Parse(s.ExamStartTime) >= subjectStartTime && DateTime.Parse(s.ExamStartTime) < subjectEndTime) ||
//                                 (DateTime.Parse(s.ExamEndTime) > subjectStartTime && DateTime.Parse(s.ExamEndTime) <= subjectEndTime))))
//                .ToList();

//            if (conflictingExams.Any())
//            {
//                throw new KeyNotFoundException($"An exam is already scheduled for at the same time.");
//            }

//        }
//    }


//    // Create a single ExamTimeTable instance
//    var examTimetable = new ExamTimeTable
//    {
//        ExamName = createexamdto.ExamName,

//        createdbyid = createexamdto.createdbyid,
//        academicyearId = createexamdto.academicyearId,
//        schoolId = createexamdto.schoolId,// Check if this is assigned correctly
//        examtypecategoryId = createexamdto.examtypecategoryId,

//        ExamClasses = new List<examclass>(),

//        examdivisions = new List<Examdivision>(),
//        examsubjects = new List<Examsubjects>()
//    };
//    foreach (var classId in createexamdto.classId)
//    {
//        var clss = await _classes.GetClassByIdAsync(classId);
//        if (clss == null)
//        {
//            throw new KeyNotFoundException($"Class not found.");
//        }

//        examTimetable.ExamClasses.Add(new examclass
//        {
//            ClassId = classId,
//            Class = clss,
//            ExamId = examTimetable.ExamID
//        });
//    }

//    // Add divisions
//    foreach (var divisionId in createexamdto.DivisionId)
//    {
//        var division = await _division.GetDivisionByIdAsync(divisionId);
//        if (division == null)
//        {
//            throw new KeyNotFoundException($"Division with ID {divisionId} not found.");
//        }

//        {
//            examTimetable.examdivisions.Add(new Examdivision
//            {
//                DivisionId = divisionId,
//                divisions = division
//            });
//        }
//    }

//    //Add subjects
//    foreach (var subject in createexamdto.Subjects)
//    {
//        var sub = await _sub.GetSubjectByIdAsync(subject.SubjectId);
//        if (sub == null)
//        {
//            throw new KeyNotFoundException($"Subject with ID {subject.SubjectId} not found.");
//        }

//        examTimetable.examsubjects.Add(new Examsubjects
//        {
//            SubjectId = subject.SubjectId,
//            ExamDate = subject.ExamDate,
//            ExamStartTime = subject.ExamStartTime,
//            ExamEndTime = subject.ExamEndTime,
//            TotalDuration = subject.TotalDuration,
//            ExamTotalQuestions = subject.ExamTotalQuestions,
//            ExamTotalMarks = subject.ExamTotalMarks,
//            ExamMinimumMarks = subject.ExamMinimumMarks,
//            portions = subject.portions,
//            // Assuming ClassId is passed or linked appropriately
//            classId = createexamdto.classId.FirstOrDefault()
//        });
//    }

//    //Add the single exam timetable to the list
//    examTimetables.Add(examTimetable);

//    //Save changes to the database
//    await _context.examtimetables.AddRangeAsync(examTimetables);
//    await _context.SaveChangesAsync();

//    return examTimetables;
//}

//public async Task<ExamSubjectsDTO> GetSubjectsByExamIdAsync(int examId)
//{
//    var exam = await _context.examtimetables
//        .Include(e => e.ExamClasses)
//            .ThenInclude(ec => ec.Class)
//        .Where(e => e.ExamID == examId)
//        .FirstOrDefaultAsync();

//    if (exam == null)
//        return null;

//    var classSubjects = await _context.ClassAndSubjects
//        .Where(cs => exam.ExamClasses.Select(ec => ec.ClassId).Contains(cs.ClassId))
//        .Include(cs => cs.Class)
//        .Include(cs => cs.Subject)
//        .ToListAsync();

//    return ExamclasssubjectMapper.ToExamSubjectsDTO(exam, classSubjects); // Ensure the mapper returns the correct type
//}


//public async Task<ExamTimeTable> GetExamWithDetailsAsync(int examId, int academicyearId)
//{
//    var exam = await _context.examtimetables
//           .Include(e => e.ExamClasses)
//               .ThenInclude(ec => ec.Class)
//           .Include(e => e.examsubjects)
//               .ThenInclude(es => es.subjects)
//           .Include(e => e.examsubjects)
//               .ThenInclude(es => es.academicyear)
//           .Where(e => e.ExamID == examId && e.examsubjects.Any(es => es.academicyearId == academicyearId))
//           .FirstOrDefaultAsync();

//    return exam;
//}
//public async Task<Dtailclassdtocs> GetExamDetailsclassAsync(int examId, int classId, int academicyearId)
//{
//    var exam = await _context.examtimetables
//        .Include(e => e.ExamClasses)
//            .ThenInclude(ec => ec.Class)
//        .Include(e => e.examsubjects)
//            .ThenInclude(es => es.subjects)
//        .Include(e => e.examsubjects)
//            .ThenInclude(es => es.academicyear)
//        .Where(e => e.ExamID == examId)
//        .FirstOrDefaultAsync();

//    if (exam == null)
//        return null;

//    Ensure to filter subjects by academicyearId here
//   var classDetails = exam.ExamClasses
//       .Where(ec => ec.ClassId == classId)
//       .Select(c => new examClassDetailsDTO
//       {
//           ClassId = c.ClassId,
//           ClassName = c.Class.Name,
//           Subjects = exam.examsubjects
//               .Where(es => es.classId == classId && es.academicyearId == academicyearId)  // Filter by academicyearId
//               .Select(es => new ExamsSubjectDetailsDTO
//               {
//                   RowId = es.Id,  // Row ID from Examsubjects
//                   SubjectId = es.SubjectId,
//                   SubjectName = es.subjects?.Name ?? string.Empty,
//                   ExamDate = es.ExamDate.ToString("yyyy-MM-dd"),
/// ExamStartTime = es.ExamStartTime,
//                   Duration = es.Duration,
//                   ExamTotalMarks = es.ExamTotalMarks ?? 0
//               })
//               .ToList()
//       })
//       .ToList();

//    return new Dtailclassdtocs
//    {
//        ExamId = exam.ExamID,
//        ExamName = exam.ExamName,
//        SchoolId = exam.schoolId,
//        AcademicyearId = academicyearId,
//        AcademicYear = exam.examsubjects
//            .FirstOrDefault(es => es.academicyearId == academicyearId)?.academicyear != null
//            ? $"{exam.examsubjects.First(es => es.academicyearId == academicyearId).academicyear.StartDate.Year}-{exam.examsubjects.First(es => es.academicyearId == academicyearId).academicyear.EndDate.Year}"
//            : null,
//        Classes = classDetails
//    };
//}
//public async Task<bool> UpdatePublishExamAsync(int examScheduleId, UpdatePublishExamDTO request)
//{
//    var examSchedule = await _context.ExamClassSchedules
//        .FirstOrDefaultAsync(e => e.ExamClassScheduleId == examScheduleId);

//    if (examSchedule == null)
//        return false;

//    examSchedule.IsPublished = true; // Always setting to true
//    _context.ExamClassSchedules.Update(examSchedule);
//    await _context.SaveChangesAsync();
//    return true;
//}


//        ====================================== Mobile API ==============================================
//        public async Task<List<ExamTimeTable>> MGetStudentExamAsync(int studentId, int schoolId)
//{
//    var student = await _context.Students.FirstOrDefaultAsync(s => s.StudentId == studentId && s.SchoolId == schoolId);
//    if (student is null) throw new Exception("Student details not found");

//    var exams = await _context.examtimetables
//                                .Include(e => e.examsubjects)
//                                    .ThenInclude(es => es.subjects)
//                                .Where(e => e.ExamClasses.Any(c => c.ClassId == student.ClassId))
//                                .ToListAsync();
//    return exams;
//}



//}










// public async Task<ExamTimeTable?> examtimetabledeleteAsync(int id)
//{
//    var table = await _context.examtimetables
//.Include(e => e.examsubjects)
////.Include(e => e.examdivisions)
//.FirstOrDefaultAsync(c => c.ExamID == id);

//    if (table is null) return null;

//    // Remove related entities
//    _context.examsubjects.RemoveRange(table.examsubjects);
//    //_context.examdivision.RemoveRange(table.examdivisions);

//    // Remove the ExamTimeTable itself
//    _context.examtimetables.Remove(table);
//    await _context.SaveChangesAsync();

//    return table;
//}

//public async Task<List<ExamTimeTable>> GetteachercreatedexamsAsync(string teacherId)
//{
//    // Check if the requesting user is a valid teacher
//    var teacher = await _userManager.FindByIdAsync(teacherId);
//    if (teacher == null)
//    {
//        throw new KeyNotFoundException($"Teacher with ID {teacherId} not found.");
//    }
//    var allteacherexams = await _context.examtimetables.Include(e => e.Class)
//        .Include(e => e.examsubjects)
//            .ThenInclude(s => s.subjects)
//     //.Include(e => e.examdivisions)
//     //.ThenInclude(ed => ed.divisions)
//     .Where(e => e.createdbyid == teacherId) // Fetch exams created by the admin
//     .ToListAsync();
//    return allteacherexams;





