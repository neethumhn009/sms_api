using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
//using SMSystem.Entity.Migrations;
using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;
using SMSystem.Entity.ModelDTO.ResultsDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Repository;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.pushnotificationservices;
using System.Linq;
using System.Threading.Tasks;
using static SMSystem.Entity.Models.Studentresults;

namespace SMSystem.Services.Repository
{
    public class ResultRepository : ResultInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ClassInterface _classInterface;
        private readonly DivisionInterface _divisionInterface;
        private readonly SubjectInterface _subjectInterface;
        private readonly ExamTimeTableInterface _examTimeTableInterface;
        private readonly GradeMarkInterface _gradeMarkInterface;
        private readonly StudentInterface _studentInterface;
        private readonly GradebookInterface _gradebookInterface;
        private readonly NotificationService _Service;
      

        public ResultRepository(ApplicationDbContext context, ClassInterface classInterface, DivisionInterface divisionInterface, SubjectInterface subjectInterface, ExamTimeTableInterface examTimeTableInterface, GradeMarkInterface gradeMarkInterface, StudentInterface studentInterface, GradebookInterface gradebookInterface, NotificationService Service)
        {
            _context = context;
            _classInterface = classInterface;
            _divisionInterface = divisionInterface;
            _subjectInterface = subjectInterface;
            _examTimeTableInterface = examTimeTableInterface;
            _gradeMarkInterface = gradeMarkInterface;
            _studentInterface = studentInterface;
            _gradebookInterface = gradebookInterface;
            _Service = Service;

        }

        public async Task<Result> CreateResultWithStudentMarksAsync(CreateresultsDTO dto)
        {
            // 1. Basic validations
            if (string.IsNullOrEmpty(dto.TeacherId)) throw new KeyNotFoundException("TeacherId is required.");

            var classExists = await _context.Classes.AnyAsync(c => c.ClassId == dto.classId);
            var divisionExists = await _context.Divisions.AnyAsync(d => d.DivisionId == dto.divisionId);
            var examExists = await _context.examtimetables.AnyAsync(e => e.ExamID == dto.examId);
            var teacherExists = await _context.Users.AnyAsync(t => t.Id == dto.TeacherId && !t.IsDeleted);

            if (!classExists) throw new KeyNotFoundException("Invalid ClassId");
            if (!divisionExists) throw new KeyNotFoundException("Invalid DivisionId");
            if (!examExists) throw new KeyNotFoundException("Invalid ExamId");
            if (!teacherExists) throw new KeyNotFoundException("Teacher not found or inactive");

            // 2. Get subject entries (Theory & Practical) for this subject name
            var subjects = await _context.Subject
                .Where(s => s.Name == dto.SubjectName && s.SchoolId == dto.schoolId && s.academicstageId == dto.academicstageId)
                .ToListAsync();

            if (subjects.Count == 0) throw new KeyNotFoundException($"Subject '{dto.SubjectName}' not found");

            var theorySubject = subjects.FirstOrDefault(s => s.SubjectType == SubjectTypeEnum.Core);
            var practicalSubject = subjects.FirstOrDefault(s => s.SubjectType == SubjectTypeEnum.Practical);

            // 3. Confirm subject(s) are scheduled in ExamSubjects
            var examSubjects = await _context.examsubjects
                .Where(es => es.examId == dto.examId &&
                            (theorySubject != null && es.SubjectId == theorySubject.SubjectId ||
                             practicalSubject != null && es.SubjectId == practicalSubject.SubjectId))
                .ToListAsync();

            if (theorySubject != null && !examSubjects.Any(e => e.SubjectId == theorySubject.SubjectId))
                theorySubject = null;

            if (practicalSubject != null && !examSubjects.Any(e => e.SubjectId == practicalSubject.SubjectId))
                practicalSubject = null;

            if (theorySubject == null && practicalSubject == null)
                throw new KeyNotFoundException("No scheduled subjects (theory or practical) found for the exam");

            // 4. Use Theory SubjectId (or Practical if theory doesn't exist) for Result record
            var resultSubjectId = theorySubject?.SubjectId ?? practicalSubject!.SubjectId;

            // 5. Check teacher allocation
            var theorySubjectId = theorySubject?.SubjectId;
            var practicalSubjectId = practicalSubject?.SubjectId;

            var isTeacherAllocated = await _context.TeacherAllocations.AnyAsync(ta =>
                ta.TeacherId == dto.TeacherId &&
                ta.ClassId == dto.classId &&
                ta.DivisionId == dto.divisionId &&
                (ta.SubjectId == theorySubjectId || ta.SubjectId == practicalSubjectId));


            if (!isTeacherAllocated)
                throw new UnauthorizedAccessException("Teacher is not allocated to this subject/class/division");

            // 6. Check for existing Result
            var existingResult = await _context.results
                .Include(r => r.studentsresults)
                .FirstOrDefaultAsync(r =>
                    r.SchoolId == dto.schoolId &&
                    r.academicYearId == dto.academicyearId &&
                    r.classId == dto.classId &&
                    r.divisionId == dto.divisionId &&
                    r.subjectId == resultSubjectId &&
                    r.examtypeId == dto.examId);

            if (existingResult != null)
            {
                var duplicateStudents = dto.StudentResults
                    .Where(s => existingResult.studentsresults.Any(sr => sr.studentid == s.studentId))
                    .Select(s => s.studentId).ToList();

                if (duplicateStudents.Any())
                    throw new ArgumentException($"Marks already entered for students: {string.Join(", ", duplicateStudents)}");

                foreach (var sr in dto.StudentResults)
                {
                    var studentResult = await BuildStudentResultAsync(sr, theorySubject, practicalSubject, examSubjects);
                    studentResult.resultId = existingResult.ResultId;
                    existingResult.studentsresults.Add(studentResult);
                }
            }
            else
            {
                existingResult = new Result
                {
                    classId = dto.classId,
                    divisionId = dto.divisionId,
                    academicYearId = dto.academicyearId,
                    SchoolId = dto.schoolId,
                    TeacherId = dto.TeacherId,
                    subjectId = resultSubjectId,
                    examtypeId = dto.examId,
                    studentsresults = new List<Studentresults>()
                };

                foreach (var sr in dto.StudentResults)
                {
                    var studentResult = await BuildStudentResultAsync(sr, theorySubject, practicalSubject, examSubjects);
                    existingResult.studentsresults.Add(studentResult);
                }

                _context.results.Add(existingResult);
            }

            await _context.SaveChangesAsync();

            // Update overall grade logic (optional)
            await UpdateOverallGradeAsync(existingResult.examtypeId, existingResult.classId, existingResult.divisionId, existingResult.academicYearId, existingResult.SchoolId, existingResult.studentsresults.Select(s => s.studentid).ToList());

            return existingResult;
        }

        private decimal ParseAndValidateMark(string? markValue, string fieldName, int studentId)
        {
            if (string.IsNullOrWhiteSpace(markValue) || markValue == "N/A")
                return 0;

            if (!decimal.TryParse(markValue, out decimal mark))
                throw new ArgumentException($"StudentId {studentId}: Invalid number format in {fieldName}");

            if (mark < 0)
                throw new ArgumentException($"StudentId {studentId}: {fieldName} cannot be negative.");

            return mark;
        }

        private async Task<Studentresults> BuildStudentResultAsync(CreateStudentResultDTO sr, Subject? theory, Subject? practical, List<Examsubjects> examSubjects)
        {
            int totalMaxMarks = 0;

            decimal written = ParseAndValidateMark(sr.WrittenMarks, "WrittenMarks", sr.studentId);
            decimal practicalMark = ParseAndValidateMark(sr.PracticalMarks, "PracticalMarks", sr.studentId);
            decimal internalM = ParseAndValidateMark(sr.InternalMarks, "InternalMarks", sr.studentId);
            decimal viva = ParseAndValidateMark(sr.VivaMarks, "VivaMarks", sr.studentId);

            if (theory != null)
            {
                written = ParseDecimal(sr.WrittenMarks);
                internalM = ParseDecimal(sr.InternalMarks);
                viva = ParseDecimal(sr.VivaMarks);

                var theoryExam = examSubjects.FirstOrDefault(e => e.SubjectId == theory.SubjectId);
                totalMaxMarks += theoryExam?.ExamTotalMarks ?? 0;
            }

            if (practical != null)
            {
                if (!string.IsNullOrWhiteSpace(sr.PracticalMarks))
                {
                    practicalMark = ParseDecimal(sr.PracticalMarks);

                    var practicalExam = examSubjects.FirstOrDefault(e => e.SubjectId == practical.SubjectId);
                    totalMaxMarks += practicalExam?.ExamTotalMarks ?? 0;
                }
                else
                {
                    throw new ArgumentException("Practical marks provided, but no practical subject scheduled.");
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(sr.PracticalMarks))
                {
                    throw new ArgumentException("Practical marks not allowed. No practical subject scheduled for this subject.");
                }

                sr.PracticalMarks = null;
            }

            decimal totalMarks = written + practicalMark + internalM + viva;
            Console.WriteLine($"StudentId: {sr.studentId}, Obtained: {totalMarks}, Max: {totalMaxMarks}");
            if (totalMarks > totalMaxMarks)
            {
                throw new ArgumentException($"StudentId {sr.studentId}: Obtained marks ({totalMarks}) cannot exceed total maximum marks ({totalMaxMarks}).");
            }
            return new Studentresults
            {
                studentid = sr.studentId,
                WrittenMarks = sr.WrittenMarks,
                PracticalMarks = sr.PracticalMarks,
                InternalMarks = sr.InternalMarks,
                VivaMarks = sr.VivaMarks,
                Grade = await CalculateGradeAsync((int)Math.Round(totalMarks), totalMaxMarks)
            };
        }

        private decimal ParseDecimal(string? val)
        {
            return decimal.TryParse(val, out var v) ? v : 0;
        }

        private async Task<string?> CalculateGradeAsync(int obtainedMarks, int totalMarks)
        {
            if (totalMarks == 0)
                return "No Grade";

            int percentage = (int)Math.Round((double)obtainedMarks * 100 / totalMarks);

            var grade = await _context.GradeMark
                .FirstOrDefaultAsync(g => percentage >= g.PercentageFrom && percentage <= g.PercentageUpto);

            return grade?.GradeName ?? "No Grade";
        }

        private async Task UpdateOverallGradeAsync(int examId, int classId, int divisionId, int academicYearId, int schoolId, List<int> studentIds)
        {
            foreach (var studentId in studentIds)
            {
                var allResults = await _context.results
                    .Include(r => r.studentsresults)
                    .Where(r => r.examtypeId == examId &&
                                r.classId == classId &&
                                r.divisionId == divisionId &&
                                r.academicYearId == academicYearId &&
                                r.SchoolId == schoolId &&
                                r.studentsresults.Any(sr => sr.studentid == studentId))
                    .ToListAsync();

                decimal totalObtained = 0;
                int totalMax = 0;

                foreach (var result in allResults)
                {
                    var examSubject = await _context.examsubjects.FirstOrDefaultAsync(es => es.examId == examId && es.SubjectId == result.subjectId);
                    int maxMarks = examSubject?.ExamTotalMarks ?? 0;

                    var studentResult = result.studentsresults.FirstOrDefault(sr => sr.studentid == studentId);
                    if (studentResult != null)
                    {
                        decimal obtained = ParseDecimal(studentResult.WrittenMarks) +
                                         ParseDecimal(studentResult.PracticalMarks) +
                                         ParseDecimal(studentResult.InternalMarks) +
                                         ParseDecimal(studentResult.VivaMarks);

                        totalObtained += obtained;
                        totalMax += maxMarks;
                    }
                }

                var overallGrade = await CalculateGradeAsync((int)Math.Round(totalObtained), totalMax);

                foreach (var result in allResults)
                {
                    result.OverallGrade = overallGrade;
                }

                await _context.SaveChangesAsync();
            }
        }

        public async Task<Result?> UpdateResultAsync(UpdateStudentResultsDTO dto)
        {
            // 1. Get Theory & Practical subject from SubjectName + SchoolId + AcademicStage
            var subjects = await _context.Subject
                .Where(s => s.Name == dto.SubjectName
                         && s.SchoolId == dto.SchoolId
                         && s.academicstageId == dto.AcademicstageId) // ✅ Added
                .ToListAsync();

            if (subjects.Count == 0)
                throw new KeyNotFoundException(
                    $"Subject '{dto.SubjectName}' not found for AcademicStageId {dto.AcademicstageId}");

            var theorySubject = subjects.FirstOrDefault(s => s.SubjectType == SubjectTypeEnum.Core);
            var practicalSubject = subjects.FirstOrDefault(s => s.SubjectType == SubjectTypeEnum.Practical);

            // 2. Validate if subject is scheduled
            var examSubjects = await _context.examsubjects
                .Where(es => es.examId == dto.ExamId &&
                            ((theorySubject != null && es.SubjectId == theorySubject.SubjectId) ||
                             (practicalSubject != null && es.SubjectId == practicalSubject.SubjectId)))
                .ToListAsync();

            if (theorySubject != null && !examSubjects.Any(e => e.SubjectId == theorySubject.SubjectId))
                theorySubject = null;

            if (practicalSubject != null && !examSubjects.Any(e => e.SubjectId == practicalSubject.SubjectId))
                practicalSubject = null;

            if (theorySubject == null && practicalSubject == null)
                throw new KeyNotFoundException("No scheduled subjects (theory or practical) found for the exam");

            var subjectId = theorySubject?.SubjectId ?? practicalSubject!.SubjectId;

            // 3. Fetch Result
            var result = await _context.results
                .Include(r => r.studentsresults)
                .FirstOrDefaultAsync(r =>
                    r.SchoolId == dto.SchoolId &&
                    r.classId == dto.ClassId &&
                    r.divisionId == dto.DivisionId &&
                    r.TeacherId == dto.TeacherId &&
                    r.academicYearId == dto.AcademicyearId &&
                    r.subjectId == subjectId &&
                    r.examtypeId == dto.ExamId);

            if (result == null)
                return null;

            // ✅ FIXED: Calculate totalMaxMarks only once
            int totalMaxMarks = 0;

            if (theorySubject != null)
            {
                var theoryExam = examSubjects.FirstOrDefault(e => e.SubjectId == theorySubject.SubjectId);
                totalMaxMarks += theoryExam?.ExamTotalMarks ?? 0;
            }

            if (practicalSubject != null)
            {
                var practicalExam = examSubjects.FirstOrDefault(e => e.SubjectId == practicalSubject.SubjectId);
                totalMaxMarks += practicalExam?.ExamTotalMarks ?? 0;
            }

            // 4. Loop through students and update
            foreach (var sr in dto.StudentResults)
            {
                int written = (int)ParseAndValidateMark(sr.WrittenMarks, "WrittenMarks", sr.StudentId);
                int practicalMark = (int)ParseAndValidateMark(sr.PracticalMarks, "PracticalMarks", sr.StudentId);
                int internalM = (int)ParseAndValidateMark(sr.InternalMarks, "InternalMarks", sr.StudentId);
                int viva = (int)ParseAndValidateMark(sr.VivaMarks, "VivaMarks", sr.StudentId);

                if (theorySubject != null)
                {
                    written = (int)ParseDecimal(sr.WrittenMarks);
                    internalM = (int)ParseDecimal(sr.InternalMarks);
                    viva = (int)ParseDecimal(sr.VivaMarks);
                }

                if (practicalSubject != null)
                {
                    if (!string.IsNullOrWhiteSpace(sr.PracticalMarks))
                    {
                        practicalMark = (int)ParseDecimal(sr.PracticalMarks);
                    }
                    else
                    {
                        throw new ArgumentException("Practical marks provided, but no practical subject scheduled.");
                    }
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(sr.PracticalMarks))
                        throw new ArgumentException("Practical marks not allowed. No practical subject scheduled for this subject.");

                    sr.PracticalMarks = null;
                }

                int totalObtained = written + practicalMark + internalM + viva;
                if (totalObtained > totalMaxMarks)
                {
                    throw new ArgumentException(
                        $"Obtained marks ({totalObtained}) cannot exceed total maximum marks ({totalMaxMarks}).");
                }

                string? grade = await CalculateGradeAsync(totalObtained, totalMaxMarks);

                var existingResult = result.studentsresults.FirstOrDefault(x => x.studentid == sr.StudentId);
                if (existingResult != null)
                {
                    existingResult.WrittenMarks = sr.WrittenMarks;
                    existingResult.PracticalMarks = sr.PracticalMarks;
                    existingResult.InternalMarks = sr.InternalMarks;
                    existingResult.VivaMarks = sr.VivaMarks;
                    existingResult.Grade = grade;
                }
                else
                {
                    result.studentsresults.Add(new Studentresults
                    {
                        studentid = sr.StudentId,
                        WrittenMarks = sr.WrittenMarks,
                        PracticalMarks = sr.PracticalMarks,
                        InternalMarks = sr.InternalMarks,
                        VivaMarks = sr.VivaMarks,
                        Grade = grade
                    });
                }
            }

            await _context.SaveChangesAsync();

            var studentIds = dto.StudentResults.Select(s => s.StudentId).ToList();
            await UpdateOverallGradeAsync(dto.ExamId, dto.ClassId, dto.DivisionId, dto.AcademicyearId, dto.SchoolId, studentIds);

            return result;
        }

        public async Task<List<Student>> GetStudentsByClassAndDivisionAsync(int classId, int divisionId)
        {
            var students = await _context.Students.Include(s => s.Class)          // Eagerly load the related Class entity
        .Include(s => s.Division)
                .Where(s => s.ClassId == classId && s.DivisionId == divisionId)

                .ToListAsync();

            return students;
        }
        public async Task<List<GradeMark>> GetGradesByExamIdAsync()
        {
            return await _context.GradeMark
                .ToListAsync();
        }
        public async Task<List<Result>> GetFilteredResultsAsync(int classId, int divisionId, int examTypeId, int schoolId, int academicyearId)
        {
            var studentresults = await _context.results
       .Include(r => r.Class)
       .Include(r => r.divisions)
       .Include(r => r.AcademicYear)
       .Include(r => r.School)
       .Include(r => r.examTimeTable)
       .Include(r => r.subjects)
       .Include(r => r.studentsresults)
           .ThenInclude(sr => sr.students)
       .Where(r => r.SchoolId == schoolId &&
                   r.academicYearId == academicyearId && r.classId == classId &&
                   r.divisionId == divisionId &&
                   r.examtypeId == examTypeId &&
                   r.studentsresults.Any(sr => sr.students.ClassId == classId && sr.students.DivisionId == divisionId))
       .ToListAsync();

            // Filter out any StudentResults where the student does not match the specified class and division
            foreach (var result in studentresults)
            {
                result.studentsresults = result.studentsresults
                    .Where(sr => sr.students.ClassId == classId && sr.students.DivisionId == divisionId)
                    .ToList();
            }

            return studentresults;
        }
        public async Task<Resultgradebookdto> GetGradebookForStudentAsync(string teacherId, int studentId, int examId)
        {
            // Fetch the selected gradebook template by examId
            var gradebookTemplate = await _gradebookInterface.GetGradebookbyexamidAsync(examId);
            if (gradebookTemplate == null)
            {
                throw new Exception("Gradebook template not found.");
            }

            // Fetch the student's class and division details
            var student = await _studentInterface.GetStudentByIdAsync(studentId);
            if (student == null)
            {
                throw new Exception("Student not found.");
            }

            // Fetch the school details separately
            string schoolName;
            if (student.SchoolId != null)
            {
                var school = await _context.Schools.FirstOrDefaultAsync(s => s.Id == student.SchoolId);
                schoolName = school?.SchoolName ?? "School not found";
            }
            else
            {
                throw new Exception("Student is not associated with a school.");
            }

            var className = student.Class.Name;
            var section = student.Division.Name;
            var studentName = $"{student.FirstName} {student.MiddelName} {student.LastName}".Trim();
            var rollNo = student.RollNo;

            // Fetch the exam details
            var exam = await _examTimeTableInterface.GetExamDetailsByIdAsync(examId);
            if (exam == null)
            {
                throw new Exception("Exam not found.");
            }
            var examName = exam.ExamName;
            var classTeacher = await _context.Assignteachers
     .FirstOrDefaultAsync(t => t.class_id == student.ClassId && t.div_id == student.DivisionId);

            if (classTeacher == null)
            {
                throw new Exception("Class teacher not found for this student.");
            }
            if (classTeacher.teacher_id != teacherId)
            {
                // If the teacherId does not match the class teacher, return null or handle it as needed
                throw new Exception("Only Classteacher can generate Gradebook."); // or throw an exception if you prefer
            }



            // Fetch the student's results for the selected exam
            var studentResults = await _context.studentresults
                .Include(r => r.results.Class)       // Include Class from Result
                .Include(r => r.results.divisions)   // Include Division from Result
                .Include(r => r.results.examTimeTable) // Include ExamTimeTable from Result
                .Include(r => r.results.subjects)    // Include Subjects from Result
                .Include(r => r.students)           // Include Students from StudentResults
                .Where(r => r.studentid == studentId && r.results.examtypeId == examId)
                .ToListAsync();

            // Fetch examSubjects and gradeMarks
            var examSubjects = await _context.examsubjects.Where(es => es.examId == examId).ToListAsync();
            var gradeMarks = await _context.GradeMark.ToListAsync();

            // Map the results to the GradebookEntryDTO
            var gradebookEntries = studentResults
                .Select(r => r.ToGradebookEntryDTO(examSubjects, gradeMarks)) // Pass the required parameters
                .ToList();


            // Map the data to the Resultgradebookdto
            return gradebookTemplate.ToResultgradebookdto(schoolName, className, section, examName, gradebookEntries, studentName, rollNo);
        }
        //public async Task<bool> UpdatePublishStatusAsync(int resultId, Result.PublishExam publishStatus)
        //{
        //    var result = await _context.results.FindAsync(resultId);

        //    if (result == null)
        //    {
        //        throw new KeyNotFoundException("Result not found");
        //    }

        //    result.publishExam = publishStatus;
        //    _context.results.Update(result);
        //    await _context.SaveChangesAsync();

        //    return true;
        //}
        public async Task<List<StudentMarkDTO>> GetSubjectMarksForStudentsAsync(int classId, int divisionId, int examTypeId, int subjectId, int academicyearId)
        {
            // Step 1: Get students of the class and division
            var students = await _context.Students
                .Where(s => s.ClassId == classId && s.DivisionId == divisionId && !s.IsDeleted && s.AcademicYearId == academicyearId)
                .ToListAsync();

            // Step 2: Get result entries for the given class/division/examType/subject
            var results = await _context.results
                .Include(r => r.studentsresults)
                    .ThenInclude(sr => sr.students)
                .Include(r => r.subjects)
                .Where(r => r.classId == classId && r.divisionId == divisionId && r.examtypeId == examTypeId && r.subjects.SubjectId == subjectId)
                .ToListAsync();

            var academicYearId = results.FirstOrDefault()?.academicYearId ?? 0;

            // Step 3: Check submission status
            bool isSubmitted = await _context.StudentResultSubmission.AnyAsync(s =>
                s.classId == classId &&
                s.divisionId == divisionId &&
                s.ExamId == examTypeId &&
                s.AcademicYearId == academicYearId &&
                s.IsSubmitted);

            // Step 4: Flatten the actual student marks
            var studentMarksDict = results
                .SelectMany(r => r.studentsresults)
                .GroupBy(sr => sr.studentid)
                .ToDictionary(g => g.Key, g => g.First());

            var subjectName = results.FirstOrDefault()?.subjects?.Name;

            // Step 5: Merge students with their marks if available
            var studentMarkList = students.Select(student =>
            {
                if (studentMarksDict.TryGetValue(student.StudentId, out var mark))
                {
                    // Student has result entry
                    return new StudentMarkDTO
                    {
                        StudentId = student.StudentId,
                        AdmissionPrefix = student.AdmissionPrefix,
                        AdmissionNumber = student.AdmissionNumber,
                        StudentName = $"{student.FirstName} {(string.IsNullOrEmpty(student.MiddelName) ? "" : student.MiddelName + " ")}{student.LastName}".Trim(),
                        RollNo = student.RollNo,
                        WrittenMarks = mark.WrittenMarks,
                        PracticalMarks = mark.PracticalMarks,
                        InternalMarks = mark.InternalMarks,
                        VivaMarks = mark.VivaMarks,
                        Grade = mark.Grade,
                        SubjectName = subjectName,
                        IsSubmitted = isSubmitted,
                        IsGradebookGenerated = mark.IsGradebookGenerated,
                        TeacherComment = mark.Teachercomment
                    };
                }
                else
                {
                    // Student has no result entry yet
                    return new StudentMarkDTO
                    {
                        StudentId = student.StudentId,
                        AdmissionPrefix = student.AdmissionPrefix,
                        AdmissionNumber = student.AdmissionNumber,
                        StudentName = $"{student.FirstName} {(string.IsNullOrEmpty(student.MiddelName) ? "" : student.MiddelName + " ")}{student.LastName}".Trim(),
                        RollNo = student.RollNo,
                        WrittenMarks = "0",
                        PracticalMarks = "0",
                        InternalMarks = null,
                        VivaMarks = null,
                        Grade = null,
                        SubjectName = subjectName,
                        IsSubmitted = isSubmitted,
                        IsGradebookGenerated = null,
                        TeacherComment = null
                    };
                }
            }).ToList();

            return studentMarkList;
        }

        public async Task<Studentresults> UpdateStudentMarksAsync(UpdateStudentMarksDTO updateStudentMarksDTO)
        {
            // Fetch the specific student result based on studentId and resultId
            var studentResult = await _context.studentresults
                                              .FirstOrDefaultAsync(sr => sr.studentid == updateStudentMarksDTO.StudentId &&
                                                                         sr.resultId == updateStudentMarksDTO.ResultId);

            // If no matching record is found, throw an exception
            if (studentResult == null)
            {
                throw new KeyNotFoundException($"No result found for Student ID {updateStudentMarksDTO.StudentId} and Result ID {updateStudentMarksDTO.ResultId}.");
            }

            // Update the Marks field
            studentResult.Marks = updateStudentMarksDTO.Marks;

            // Save changes to the database
            await _context.SaveChangesAsync();

            // Return the updated student result
            return studentResult;
        }

        public async Task<List<Result>> GetFilteredResultsByStudentAsync(int studentId, int schoolId, int academicyearId)
        {
            var studentresults = await _context.results
                .Include(r => r.Class)
                .Include(r => r.divisions)
                .Include(r => r.AcademicYear)
                .Include(r => r.School)
                .Include(r => r.examTimeTable)
                .Include(r => r.subjects)
                .Include(r => r.studentsresults)
                    .ThenInclude(sr => sr.students)
                .Where(r => r.SchoolId == schoolId &&
                            r.academicYearId == academicyearId &&
                            r.studentsresults.Any(sr => sr.studentid == studentId))
                .ToListAsync();

            // Filter out StudentResults that do not match the specified student
            foreach (var result in studentresults)
            {
                result.studentsresults = result.studentsresults
                    .Where(sr => sr.studentid == studentId)
                    .ToList();
            }

            return studentresults;
        }

        public async Task<List<Result>> GetFilteredResultsByStudentAsync(int studentId, int schoolId, int academicyearId, int? examId)
        {
            var query = _context.results
                .Include(r => r.Class)
                .Include(r => r.divisions)
                .Include(r => r.AcademicYear)
                .Include(r => r.School)
                .Include(r => r.examTimeTable)
                .Include(r => r.subjects)
                .Include(r => r.studentsresults)
                    .ThenInclude(sr => sr.students)
                .Where(r => r.SchoolId == schoolId &&
                            r.academicYearId == academicyearId &&
                            r.studentsresults.Any(sr => sr.studentid == studentId));

            if (examId.HasValue)
            {
                query = query.Where(r => r.examtypeId == examId.Value);
            }

            var studentresults = await query.ToListAsync();

            // Filter out StudentResults that do not match the specified student
            foreach (var result in studentresults)
            {
                result.studentsresults = result.studentsresults
                    .Where(sr => sr.studentid == studentId)
                    .ToList();
            }

            return studentresults;
        }

        public async Task<List<resultSubjectDTO>> GetSubjectsByTeacherClassAsync(string teacherId, int classId, int divisionId)
        {
            // Check if the teacher is assigned to the given class and division
            bool isAssigned = await _context.TeacherClasses
                .AnyAsync(tc => tc.TeacherId == teacherId && tc.ClassId == classId && tc.DivisionId == divisionId);

            if (!isAssigned)
            {
                return new List<resultSubjectDTO>(); // Return empty list if the teacher is not assigned
            }

            // Fetch the subject IDs linked to the class
            var classSubjectIds = await _context.ClassAndSubjects
                .Where(cs => cs.ClassId == classId)
                .Select(cs => cs.SubjectId)
                .ToListAsync();

            // Fetch the subjects taught by the teacher that match the class subjects
            var subjects = await _context.TeacherSubjects
                .Where(ts => ts.TeacherId == teacherId && classSubjectIds.Contains(ts.subjectId))
                .Select(ts => new resultSubjectDTO
                {
                    SubjectId = ts.Subject.SubjectId,
                    SubjectName = ts.Subject.Name
                })
                .ToListAsync();

            return subjects;
        }
        public async Task<StudentResultPublish?> PublishResultAsync(ResultPublishStatusDto dto)
        {
            // Step 1: Check if result records exist
            var resultExists = await _context.results.AnyAsync(r =>
                r.classId == dto.ClassId &&
                r.divisionId == dto.DivisionId &&
                r.examtypeId == dto.ExamId && // assuming examtypeId is same as ExamId here?
                r.academicYearId == dto.AcademicYearId);

            if (!resultExists)
                return null; // ⛔ No results entered yet — don't allow publishing

            // Step 2: Check if already published
            var alreadyPublished = await _context.studentresultpublish
                .FirstOrDefaultAsync(x => x.classId == dto.ClassId &&
                                          x.divisionId == dto.DivisionId &&
                                          x.ExamId == dto.ExamId &&
                                          x.AcademicYearId == dto.AcademicYearId);

            if (alreadyPublished != null)
            {
                alreadyPublished.IsPublished = true;
                alreadyPublished.PublishedDate = DateTime.Now;
            }
            else
            {
                var publish = new StudentResultPublish
                {
                    classId = dto.ClassId,
                    divisionId = dto.DivisionId,
                    ExamId = dto.ExamId,
                    AcademicYearId = dto.AcademicYearId,
                    PublishedDate = DateTime.Now,
                    IsPublished = true
                };

                await _context.studentresultpublish.AddAsync(publish);
            }

            await _context.SaveChangesAsync();

            return await _context.studentresultpublish
                .FirstOrDefaultAsync(x => x.classId == dto.ClassId &&
                                          x.divisionId == dto.DivisionId &&
                                          x.ExamId == dto.ExamId &&
                                          x.AcademicYearId == dto.AcademicYearId);
        }

        public async Task<List<StudentResultPublish>> BulkPublishResultAsync(BulkResultPublishDto dto)
        {
            var exam = await _context.examtimetables
                .Include(e => e.Class)
                .FirstOrDefaultAsync(e => e.ExamID == dto.ExamId);

            if (exam == null || exam.classid == null)
                return new List<StudentResultPublish>();

            var classId = exam.classid.Value;

            var divisions = await _context.Divisions
                .Where(d => d.ClassId == classId)
                .ToListAsync();

            var publishedList = new List<StudentResultPublish>();

            foreach (var division in divisions)
            {
                // ✅ Check if any result exists for the (class, division, exam, academic year)
                var resultExists = await _context.results.AnyAsync(r =>
                    r.classId == classId &&
                    r.divisionId == division.DivisionId &&
                    r.examtypeId == dto.ExamId && // ⚠️ Confirm this is the same as ExamTimeTable.ExamID
                    r.academicYearId == dto.AcademicYearId);

                if (!resultExists)
                    continue; // ⛔ Skip this division if no results exist

                var existingPublish = await _context.studentresultpublish.FirstOrDefaultAsync(x =>
                    x.classId == classId &&
                    x.divisionId == division.DivisionId &&
                    x.ExamId == dto.ExamId &&
                    x.AcademicYearId == dto.AcademicYearId);

                if (existingPublish != null)
                {
                    existingPublish.IsPublished = true;
                    existingPublish.PublishedDate = DateTime.Now;
                    publishedList.Add(existingPublish);
                }
                else
                {
                    var publish = new StudentResultPublish
                    {
                        classId = classId,
                        divisionId = division.DivisionId,
                        ExamId = dto.ExamId,
                        AcademicYearId = dto.AcademicYearId,
                        PublishedDate = DateTime.Now,
                        IsPublished = true
                    };

                    await _context.studentresultpublish.AddAsync(publish);
                    publishedList.Add(publish);
                }

            }

            await _context.SaveChangesAsync();
            return publishedList;
        }

        public async Task<StudentResultSubmission> SubmitResultAsync(SubmissionStatusUpdateDTO dto)
        {
            var alreadyPublished = await _context.StudentResultSubmission
                .FirstOrDefaultAsync(x => x.classId == dto.ClassId &&
                                          x.divisionId == dto.DivisionId &&
                                          x.ExamId == dto.ExamId &&
                                          x.AcademicYearId == dto.AcademicYearId);

            if (alreadyPublished != null)
            {
                alreadyPublished.IsSubmitted = true;
                alreadyPublished.SubmissionDate = DateTime.Now;
            }
            else
            {
                var publish = new StudentResultSubmission
                {
                    classId = dto.ClassId,
                    divisionId = dto.DivisionId,
                    ExamId = dto.ExamId,
                    AcademicYearId = dto.AcademicYearId,
                    SubmissionDate = DateTime.Now,
                    IsSubmitted = true
                };

                await _context.StudentResultSubmission.AddAsync(publish);
            }

            await _context.SaveChangesAsync();
            var schoolId = await _context.Classes
      .Where(c => c.ClassId == dto.ClassId)
      .Select(c => c.SchoolId)
      .FirstOrDefaultAsync();

            if (schoolId != 0)
            {
                // ==========================
                // 3️⃣ Admin Notification Control
                // ==========================
                var acceptedAdminNames = new[] { "Result Submitted" };

                var adminNotifControls = await _context.Notificationcontrols
                    .Include(n => n.NotificationChannels)
                    .Where(n => n.Enable == true &&
                                acceptedAdminNames.Contains(n.NotificationName.Trim().ToLower()) &&
                                n.SchoolId == schoolId)
                    .ToListAsync();

                var adminNotifControl = adminNotifControls
                    .OrderBy(n => Array.IndexOf(acceptedAdminNames, n.NotificationName.Trim().ToLower()))
                    .FirstOrDefault();

                if (adminNotifControl != null)
                {
                    var tableChannels = adminNotifControl.NotificationChannels
                        .Where(nc => nc.UserType.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                        .Select(nc => nc.NotificationChannelName.ToLower())
                        .Distinct()
                        .ToList();

                    bool saveToDb = tableChannels.Contains("notification");
                    bool sendPush = tableChannels.Contains("pushnotification");

                    var messageText = $"Results for Class {dto.ClassId} Division {dto.DivisionId} Exam {dto.ExamId} have been submitted.";

                    if (saveToDb || sendPush)
                    {
                        // ==========================
                        //  Get role IDs for super_admin, admin, mis_admin
                        // ==========================
                        var targetRoleNames = new[] {  "it_head" };
                        var roleIds = await _context.Roles
                            .Where(r => targetRoleNames.Contains(r.Name))
                            .Select(r => r.Id)
                            .ToListAsync();

                        // 5️⃣ Get user IDs in these roles
                        var adminUserIds = await _context.UserRoles
                            .Where(ur => roleIds.Contains(ur.RoleId))
                            .Select(ur => ur.UserId)
                            .Distinct()
                            .ToListAsync();

                        // 6️⃣ Filter by school
                        var adminUsersInSchool = await _context.Users
                            .Where(u => adminUserIds.Contains(u.Id) && u.SchoolId == schoolId)
                            .Select(u => u.Id)
                            .ToListAsync();

                        // ==========================
                        // Save notifications to DB
                        // ==========================
                        if (saveToDb && adminUsersInSchool.Any())
                        {
                            await _Service.SaveadminNotificationsAsync(
                                adminUsersInSchool,
                                "Result Submitted",
                                messageText,
                                "System" // senderId
                            );
                        }

                        
                    }
                }
            }


            return await _context.StudentResultSubmission
                .FirstOrDefaultAsync(x => x.classId == dto.ClassId &&
                                          x.divisionId == dto.DivisionId &&
                                          x.ExamId == dto.ExamId &&
                                          x.AcademicYearId == dto.AcademicYearId);
        }
        //   public async Task<SubjectPerformanceDTO?> GetSubjectPerformanceAsync(
        //string teacherId,
        //int classId,
        //int divisionId,
        //string subjectName,
        //int schoolId,
        //int month,
        //int year)
        //   {
        //       Console.WriteLine($"START: teacherId={teacherId}, classId={classId}, divisionId={divisionId}, subjectName={subjectName}, month={month}, year={year}");

        //       // 1. Find published exams for class in the given month/year
        //       var exams = await _context.examtimetables
        //           .Where(e => e.classid == classId && e.ExamPublished &&
        //                       e.fromdate.HasValue &&
        //                       e.fromdate.Value.Month == month &&
        //                       e.fromdate.Value.Year == year)
        //           .ToListAsync();

        //       Console.WriteLine($"Found {exams.Count} exams");
        //       if (!exams.Any()) return null;

        //       var examIds = exams.Select(e => e.ExamID).ToList();

        //       // 2. Get theory and practical subject IDs by name
        //       var theorySubject = await _context.Subject.FirstOrDefaultAsync(s =>
        //           s.Name == subjectName &&
        //           s.SchoolId == schoolId &&
        //           s.SubjectType == SubjectTypeEnum.Core);

        //       var practicalSubject = await _context.Subject.FirstOrDefaultAsync(s =>
        //           s.Name == subjectName &&
        //           s.SchoolId == schoolId &&
        //           s.SubjectType == SubjectTypeEnum.Practical);

        //       if (theorySubject == null)
        //           throw new InvalidOperationException($"❌ Theory subject not found for '{subjectName}'.");

        //       // 3. Get Result records using only the theory subject ID (only one saved in DB)
        //       var resultIds = await _context.results
        //           .Where(r => examIds.Contains(r.examtypeId) &&
        //                       r.TeacherId == teacherId &&
        //                       r.classId == classId &&
        //                       r.divisionId == divisionId &&
        //                       r.subjectId == theorySubject.SubjectId)
        //           .Select(r => r.ResultId)
        //           .ToListAsync();

        //       Console.WriteLine($"Found {resultIds.Count} result records.");
        //       if (!resultIds.Any()) return null;

        //       // 4. Get student results
        //       var studentResults = await _context.studentresults
        //           .Where(sr => resultIds.Contains(sr.resultId))
        //           .ToListAsync();

        //       Console.WriteLine($"Found {studentResults.Count} student results.");
        //       if (!studentResults.Any()) return null;

        //       int total = studentResults.Count;
        //       int avg = 0, good = 0, excellent = 0;

        //       foreach (var sr in studentResults)
        //       {
        //           int written = reParse(sr.WrittenMarks);
        //           int practical = reParse(sr.PracticalMarks);
        //           int internalM = reParse(sr.InternalMarks);
        //           int viva = reParse(sr.VivaMarks);
        //           int direct = reParse(sr.Marks);

        //           Console.WriteLine($"Student {sr.studentid}: Written={written}, Practical={practical}, Internal={internalM}, Viva={viva}, Direct={direct}");

        //           double totalMark = 0;

        //           if (theorySubject != null && practicalSubject == null)
        //           {
        //               // Theory only  use written + internal
        //               totalMark = written + internalM;
        //           }
        //           else if (theorySubject != null && practicalSubject != null)
        //           {
        //               // Theory + practical
        //               totalMark = written + internalM + practical;
        //           }
        //           else if (theorySubject == null && practicalSubject != null)
        //           {
        //               // Only practical
        //               totalMark = practical;
        //           }
        //           else
        //           {
        //               // Fallback: use Marks directly
        //               totalMark = direct;
        //           }

        //           int finalMark = (int)Math.Round(totalMark);
        //           Console.WriteLine($" → Final mark: {finalMark}");

        //           if (finalMark >= 90)
        //               excellent++;
        //           else if (finalMark >= 70)
        //               good++;
        //           else if (finalMark >= 50)
        //               avg++;
        //       }

        //       Console.WriteLine($"Total: {total}, Avg: {avg}, Good: {good}, Excellent: {excellent}");

        //       return new SubjectPerformanceDTO
        //       {
        //           TotalStudents = total,
        //           studentsAverageCount = avg,
        //           studentsGoodCount = good,
        //           studentsExcellentCount = excellent,
        //           AveragePercent = Math.Round((double)avg / total * 100, 2),
        //           GoodPercent = Math.Round((double)good / total * 100, 2),
        //           ExcellentPercent = Math.Round((double)excellent / total * 100, 2)
        //       };
        //   }


        public async Task<SubjectPerformanceDTO?> GetSubjectPerformanceAsync(
    string teacherId,
    int classId,
    int divisionId,
    int subjectId,          // ← CHANGED: subjectId instead of subjectName
    int schoolId,
    int month,
    int year)
        {
            Console.WriteLine($"START: teacherId={teacherId}, classId={classId}, divisionId={divisionId}, subjectId={subjectId}, month={month}, year={year}");

            // 0) Load the given subject & resolve the theory(Core) counterpart if needed
            var givenSubject = await _context.Subject
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SubjectId == subjectId && s.SchoolId == schoolId);

            if (givenSubject == null)
                throw new InvalidOperationException($"❌ Subject not found for SubjectId={subjectId} in SchoolId={schoolId}.");

            // If the provided id is Practical, find its Core counterpart by name; 
            // If it's Core, use as-is.
            var theorySubject = givenSubject.SubjectType == SubjectTypeEnum.Core
                ? givenSubject
                : await _context.Subject.AsNoTracking().FirstOrDefaultAsync(s =>
                    s.Name == givenSubject.Name &&
                    s.SchoolId == schoolId &&
                    s.SubjectType == SubjectTypeEnum.Core);

            if (theorySubject == null)
                throw new InvalidOperationException($"❌ Theory (Core) subject not found for '{givenSubject.Name}'.");

            // Try to find the Practical counterpart (optional)
            var practicalSubject = await _context.Subject
                .AsNoTracking()
                .FirstOrDefaultAsync(s =>
                    s.Name == theorySubject.Name &&
                    s.SchoolId == schoolId &&
                    s.SubjectType == SubjectTypeEnum.Practical);

            // 1) Find published exams for class in the given month/year
            var exams = await _context.examtimetables
                .AsNoTracking()
                .Where(e => e.classid == classId
                            && e.ExamPublished
                            && e.fromdate.HasValue
                            && e.fromdate.Value.Month == month
                            && e.fromdate.Value.Year == year)
                .Select(e => new { e.ExamID })
                .ToListAsync();

            Console.WriteLine($"Found {exams.Count} exams");
            if (exams.Count == 0) return null;

            var examIds = exams.Select(e => e.ExamID).ToList();

            // 2) Get Result records using the THEORY subject ID (only one saved in DB)
            var resultIds = await _context.results
                .AsNoTracking()
                .Where(r => examIds.Contains(r.examtypeId)
                            && r.TeacherId == teacherId
                            && r.classId == classId
                            && r.divisionId == divisionId
                            && r.subjectId == theorySubject.SubjectId)
                .Select(r => r.ResultId)
                .ToListAsync();

            Console.WriteLine($"Found {resultIds.Count} result records.");
            if (resultIds.Count == 0) return null;

            // 3) Get student results
            var studentResults = await _context.studentresults
                .AsNoTracking()
                .Where(sr => resultIds.Contains(sr.resultId))
                .ToListAsync();

            Console.WriteLine($"Found {studentResults.Count} student results.");
            if (studentResults.Count == 0) return null;

            int total = studentResults.Count;
            int avg = 0, good = 0, excellent = 0;

            foreach (var sr in studentResults)
            {
                int written = reParse(sr.WrittenMarks);
                int practical = reParse(sr.PracticalMarks);
                int internalM = reParse(sr.InternalMarks);
                int viva = reParse(sr.VivaMarks);
                int direct = reParse(sr.Marks);

                Console.WriteLine($"Student {sr.studentid}: Written={written}, Practical={practical}, Internal={internalM}, Viva={viva}, Direct={direct}");

                double totalMark;

                // Same rules you had, but driven by presence of practical counterpart
                if (theorySubject != null && practicalSubject == null)
                {
                    // Theory only → written + internal
                    totalMark = written + internalM;
                }
                else if (theorySubject != null && practicalSubject != null)
                {
                    // Theory + practical → written + internal + practical
                    totalMark = written + internalM + practical;
                }
                else if (theorySubject == null && practicalSubject != null)
                {
                    // Only practical
                    totalMark = practical;
                }
                else
                {
                    // Fallback: use direct marks
                    totalMark = direct;
                }

                int finalMark = (int)Math.Round(totalMark);
                Console.WriteLine($" → Final mark: {finalMark}");

                if (finalMark >= 90) excellent++;
                else if (finalMark >= 70) good++;
                else if (finalMark >= 50) avg++;
            }

            Console.WriteLine($"Total: {total}, Avg: {avg}, Good: {good}, Excellent: {excellent}");

            // Guard divide by zero (though we returned earlier if total==0)
            double denom = Math.Max(1, total);

            return new SubjectPerformanceDTO
            {
                TotalStudents = total,
                studentsAverageCount = avg,
                studentsGoodCount = good,
                studentsExcellentCount = excellent,
                AveragePercent = Math.Round(avg / denom * 100, 2),
                GoodPercent = Math.Round(good / denom * 100, 2),
                ExcellentPercent = Math.Round(excellent / denom * 100, 2)
            };
        }


        //Helper
        private int reParse(string? value)
        {
            return int.TryParse(value, out int result) ? result : 0;
        }

        // Helper


        private async Task SendNotificationToParentsAsync(int classId, int divisionId, int examId, int academicYearId)
        {
            var students = await _context.Students
                .Where(s => s.ClassId == classId &&
                            s.DivisionId == divisionId &&
                            s.AcademicYearId == academicYearId &&
                            !s.IsDeleted)
                .Include(s => s.ParentStudents)
                    .ThenInclude(ps => ps.Parent)
                .Include(s => s.Class)
                .Include(s => s.Division)
                .ToListAsync();

            var rawClassName = students.FirstOrDefault()?.Class?.Name ?? "";
            string classDisplayName;

            if (int.TryParse(rawClassName, out _))
            {
                classDisplayName = $"Class {rawClassName}";
            }
            else
            {
                classDisplayName = rawClassName;
            }

            var divisionName = students.FirstOrDefault()?.Division?.Name ?? "Division";

            var notifications = new List<Notification>();

            foreach (var student in students)
            {
                foreach (var ps in student.ParentStudents)
                {
                    var parent = ps.Parent;
                    if (parent != null && parent.isParentLoginRequired == true)
                    {
                        notifications.Add(new Notification
                        {
                            ParentId = parent.Id,
                            Title = "Result Published",
                            Message = $"Results for {classDisplayName} - {divisionName} have been published.",
                            CreatedAt = DateTime.Now,
                            IsRead = false
                        });
                    }
                }
            }

            if (notifications.Any())
            {
                await _context.Notifications.AddRangeAsync(notifications);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<DashboardSubjectPerformanceDTO?> GetDashboardSubjectPerformanceAsync(
    string teacherId, int classId, int divisionId, int subjectId, int schoolId, int month, int year)
        {
            Console.WriteLine($"DASHBOARD START: teacherId={teacherId}, classId={classId}, divisionId={divisionId}, subjectId={subjectId}, schoolId={schoolId}, month={month}, year={year}");

            // ---------- Subject resolution (prefer Core/Theory) ----------
            var given = await _context.Subject
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SubjectId == subjectId && s.SchoolId == schoolId);

            if (given == null) return null;

            var core = given.SubjectType == SubjectTypeEnum.Core
                ? given
                : await _context.Subject.AsNoTracking()
                    .FirstOrDefaultAsync(s =>
                        s.SchoolId == schoolId &&
                        s.Name == given.Name &&
                        s.SubjectType == SubjectTypeEnum.Core);

            string practicalNameBase = core != null ? core.Name : given.Name;
            var practical = await _context.Subject.AsNoTracking()
                .FirstOrDefaultAsync(s =>
                    s.SchoolId == schoolId &&
                    s.Name == practicalNameBase &&
                    s.SubjectType == SubjectTypeEnum.Practical);

            var resultsSubjectId = core != null ? core.SubjectId : given.SubjectId;

            // ---------- Month window (DateOnly) ----------
            var monthStart = new DateOnly(year, month, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);

            // ---------- Base JOIN query (results ↔ examtimetables) ----------
            var baseQuery =
                from r in _context.results.AsNoTracking()
                join e in _context.examtimetables.AsNoTracking() on r.examtypeId equals e.ExamID
                where
                    r.subjectId == resultsSubjectId &&
                    r.classId == classId &&
                    (r.divisionId == divisionId || r.divisionId == 0 || r.divisionId == null) &&
                    e.classid == classId &&
                    e.ExamPublished == true &&
                    e.fromdate.HasValue
                select new { r, e };

            // Month overlap
            baseQuery = baseQuery.Where(x =>
                (
                    x.e.todate.HasValue &&
                    x.e.todate.Value >= monthStart &&
                    x.e.fromdate.Value <= monthEnd
                )
                ||
                (
                    !x.e.todate.HasValue &&
                    x.e.fromdate.Value >= monthStart &&
                    x.e.fromdate.Value <= monthEnd
                )
            );

            // ---------- Try strict teacher first ----------
            var resultIds = await baseQuery
                .Where(x => x.r.TeacherId == teacherId)
                .Select(x => x.r.ResultId)
                .Distinct()
                .ToListAsync();

            if (resultIds.Count == 0)
            {
                resultIds = await baseQuery
                    .Select(x => x.r.ResultId)
                    .Distinct()
                    .ToListAsync();
            }

            if (resultIds.Count == 0) return null;

            // ---------- Load student results (NEED resultId here) ----------
            var rows = await _context.studentresults
                .AsNoTracking()
                .Where(sr => resultIds.Contains(sr.resultId))
                .Select(sr => new
                {
                    sr.resultId,
                    sr.WrittenMarks,
                    sr.PracticalMarks,
                    sr.InternalMarks,
                    sr.Marks
                })
                .ToListAsync();

            if (rows.Count == 0) return null;

            // ===== Helpers =====
            static (double obtained, double? outOf) ExtractNumbers(string? raw)
            {
                // Handles: "50/50", "50 / 50", "50 of 50", "50 out of 50", "score 50 - 50", "50"
                if (string.IsNullOrWhiteSpace(raw)) return (0d, null);
                var s = raw.Trim();

                // Try a/b first
                int slash = s.IndexOf('/');
                if (slash >= 0)
                {
                    var left = s[..slash].Trim();
                    var right = s[(slash + 1)..].Trim();
                    double.TryParse(left, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var a);
                    if (double.TryParse(right, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var b) && b > 0)
                        return (a, b);
                    return (a, null);
                }

                // General: pick first two numeric tokens anywhere
                var matches = System.Text.RegularExpressions.Regex.Matches(
                    s,
                    @"(?<!\d)(\d+(?:\.\d+)?)(?!\d)",
                    System.Text.RegularExpressions.RegexOptions.CultureInvariant);

                if (matches.Count >= 2)
                {
                    var aStr = matches[0].Groups[1].Value;
                    var bStr = matches[1].Groups[1].Value;
                    double.TryParse(aStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var a);
                    if (double.TryParse(bStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var b) && b > 0)
                        return (a, b);
                    return (a, null);
                }

                if (matches.Count == 1)
                {
                    var aStr = matches[0].Groups[1].Value;
                    double.TryParse(aStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var a);
                    return (a, null);
                }

                return (0d, null);
            }

            // Build intermediate list: for each row compute obtained sum and denominator sum (if any).
            var interim = new List<(int resultId, double obtained, double denom, bool hasAnyDenom)>(rows.Count);

            foreach (var sr in rows)
            {
                // Prefer combined if it has numbers; else use components relevant to subject type
                var m = ExtractNumbers(sr.Marks);
                var combinedHasNums = m.obtained > 0 || (m.outOf.HasValue && m.outOf.Value > 0);

                double obtained = 0d;
                double denom = 0d;
                bool hasAnyDenom = false;

                if (combinedHasNums)
                {
                    obtained += m.obtained;
                    if (m.outOf.HasValue && m.outOf.Value > 0) { denom += m.outOf.Value; hasAnyDenom = true; }
                }
                else
                {
                    var w = ExtractNumbers(sr.WrittenMarks);
                    var i = ExtractNumbers(sr.InternalMarks);
                    var p = ExtractNumbers(sr.PracticalMarks);

                    if (core != null && practical == null)
                    {
                        obtained += w.obtained + i.obtained;
                        if (w.outOf is > 0) { denom += w.outOf.Value; hasAnyDenom = true; }
                        if (i.outOf is > 0) { denom += i.outOf.Value; hasAnyDenom = true; }
                    }
                    else if (core != null && practical != null)
                    {
                        obtained += w.obtained + i.obtained + p.obtained;
                        if (w.outOf is > 0) { denom += w.outOf.Value; hasAnyDenom = true; }
                        if (i.outOf is > 0) { denom += i.outOf.Value; hasAnyDenom = true; }
                        if (p.outOf is > 0) { denom += p.outOf.Value; hasAnyDenom = true; }
                    }
                    else if (core == null && practical != null)
                    {
                        obtained += p.obtained;
                        if (p.outOf is > 0) { denom += p.outOf.Value; hasAnyDenom = true; }
                    }
                    else
                    {
                        obtained += m.obtained; // fallback to combined obtained (even if denom missing)
                        if (m.outOf is > 0) { denom += m.outOf.Value; hasAnyDenom = true; }
                    }
                }

                // Keep the row even if denom==0 for now; we'll normalize later by per-exam max
                if (obtained < 0) obtained = 0;
                interim.Add((sr.resultId, obtained, denom, hasAnyDenom));
            }

            if (interim.Count == 0) return null;

            // For rows WITHOUT any explicit denominator, normalize by the MAX obtained within the same exam (resultId)
            // Build max-obtained per resultId from rows that share that resultId.
            var maxObtainedByResult = interim
                .GroupBy(x => x.resultId)
                .ToDictionary(g => g.Key, g => g.Max(x => x.obtained));

            // Compute final percentages
            int total = 0, exc = 0, good = 0, avg = 0, below = 0;

            foreach (var x in interim)
            {
                double denom = x.denom;
                if (!x.hasAnyDenom)
                {
                    // No explicit denom anywhere → use max obtained for that exam as the "out-of"
                    denom = maxObtainedByResult.TryGetValue(x.resultId, out var mx) && mx > 0 ? mx : 0;
                }

                if (denom <= 0) continue; // still cannot compute

                var percent = (x.obtained / denom) * 100.0;
                if (percent < 0) percent = 0;
                if (percent > 100) percent = 100;

                total++;
                if (percent >= 90.0) exc++;
                else if (percent >= 70.0) good++;
                else if (percent >= 50.0) avg++;
                else below++;
            }

            if (total == 0) return null;

            double d = total;

            return new DashboardSubjectPerformanceDTO
            {
                TotalStudents = total,
                StudentsExcellentCount = exc,
                StudentsGoodCount = good,
                StudentsAverageCount = avg,
                StudentsBelow50Count = below,

                ExcellentPercent = Math.Round(exc / d * 100, 2),
                GoodPercent = Math.Round(good / d * 100, 2),
                AveragePercent = Math.Round(avg / d * 100, 2),
                Below50Percent = Math.Round(below / d * 100, 2),

                Buckets = new List<PerformanceBucketDTO>
        {
            new() { Label = "Excellent (≥90%)", Percent = Math.Round(exc   / d * 100, 2), Count = exc   },
            new() { Label = "Good (70–89%)",    Percent = Math.Round(good  / d * 100, 2), Count = good  },
            new() { Label = "Average (50–69%)", Percent = Math.Round(avg   / d * 100, 2), Count = avg   },
            new() { Label = "Below 50%",        Percent = Math.Round(below / d * 100, 2), Count = below },
        }
            };
        }

        private static int ReParse(string? s) => int.TryParse(s, out var v) ? v : 0;
    }


}



