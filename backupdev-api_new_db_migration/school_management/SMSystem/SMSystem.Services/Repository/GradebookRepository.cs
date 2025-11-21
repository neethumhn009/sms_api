using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.GradebookDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Services.Repository
{
    public class GradebookRepository : GradebookInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ExamTimeTableInterface _exm;

        // Constructor
        public GradebookRepository(ApplicationDbContext context, ExamTimeTableInterface exm)
        {
            _context = context;
            _exm = exm;
        }



        public async Task<Gradebook> CreateGradebookAsync(Gradebook grade)
        {
            // Check if a Gradebook with the same CertificateName, ExamId, and SchoolId already exists
            bool gradebookExists = await _context.Gradebook
                .AnyAsync(g => g.CertificateName == grade.CertificateName
                            && g.ExamId == grade.ExamId
                            && g.SchoolId == grade.SchoolId);

            if (gradebookExists)
            {
                throw new Exception("A gradebook with the same Certificate Name, Exam ID, and School ID already exists.");
            }

            await _context.Gradebook.AddAsync(grade);
            await _context.SaveChangesAsync();
            return grade;
        }


        public async Task<List<Gradebook>> GetAllAsync(int schoolId)
        {

            return await _context.Gradebook
                .Where(s => s.SchoolId == schoolId)
                 .Include(g => g.ExamTimeTable)
                .ToListAsync();

        }

        public async Task<Gradebook?> GetGradebookByIdAsync(int id)
        {
            var txtb = await _context.Gradebook
                 .Include(g => g.ExamTimeTable)
                .FirstOrDefaultAsync(c => c.GradebookId == id);

            if (txtb == null) return null;

            return txtb;

        }

        public async Task<Gradebook?> UpdateGradebookAsync(int Id, Gradebook gradebook)
        {
            var existingGradebook = await _context.Gradebook.FirstOrDefaultAsync(s => s.GradebookId == Id);
            if (existingGradebook is null) return null;

            // Check if another gradebook with the same attributes exists
            bool duplicateExists = await _context.Gradebook
                .AnyAsync(g => g.CertificateName == gradebook.CertificateName
                            && g.ExamId == gradebook.ExamId
                            && g.SchoolId == gradebook.SchoolId
                            && g.GradebookId != Id); // Exclude the current gradebook

            if (duplicateExists)
            {
                throw new Exception("A gradebook with the same Certificate Name, Exam ID, and School ID already exists.");
            }

            // Update fields
            existingGradebook.CertificateName = gradebook.CertificateName;
            existingGradebook.ExamCenter = gradebook.ExamCenter;
            existingGradebook.ExamId = gradebook.ExamId;
            existingGradebook.BodyText = gradebook.BodyText;
            existingGradebook.FooterText = gradebook.FooterText;
            existingGradebook.PrintingDate = gradebook.PrintingDate;
            existingGradebook.ResultDate = gradebook.ResultDate;
            existingGradebook.BackgroundImage = gradebook.BackgroundImage ?? existingGradebook.BackgroundImage;

            await _context.SaveChangesAsync();
            return existingGradebook;
        }

        public async Task<Gradebook?> DeleteGradebookAsync(int id)
        {
            var cls = await _context.Gradebook.FirstOrDefaultAsync(c => c.GradebookId == id);
            if (cls is null) return null;

            _context.Gradebook.Remove(cls);
            await _context.SaveChangesAsync();
            return cls;

        }
        public async Task<Gradebook?> GetGradebookbyexamidAsync(int examid)
        {
            var examgradebook = await _context.Gradebook.FirstOrDefaultAsync(c => c.ExamId == examid);

            if (examgradebook == null) return null;

            return examgradebook;
        }
        public async Task<ParentGradebookDTO?> GetParentGradebookViewAsync(int studentId)
        {
            var student = await _context.Students
                .Include(s => s.Class)
                .Include(s => s.Division)
                .FirstOrDefaultAsync(s => s.StudentId == studentId);

            if (student == null) return null;

            var results = await _context.studentresults
                .Include(sr => sr.results)
                    .ThenInclude(r => r.subjects)
                .Where(sr => sr.studentid == studentId)
                .ToListAsync();

            if (!results.Any()) return null;

            var subjectPerformances = results.Select(sr => new SubjectPerformanceDTO
            {
                SubjectName = sr.results.subjects?.Name ?? "N/A",
                ExamScore = sr.results.ExamScore,
                AssignmentScore = sr.results.AssignmentScore,
                FinalGrade = CalculateGrade(sr.results.ExamScore)
            }).ToList();

            var overallPercentage = subjectPerformances.Average(sp => sp.ExamScore);
            var overallGrade = CalculateGrade((int)overallPercentage);

            return new ParentGradebookDTO
            {
                StudentId = studentId,
                StudentName = $"{student.FirstName} {student.LastName}",
                ClassName = student.Class?.Name ?? "N/A",
                DivisionName = student.Division?.Name ?? "N/A",
                SubjectPerformances = subjectPerformances,
                OverallPercentage = (decimal)overallPercentage,
                OverallGrade = overallGrade
            };
        }

        private static string CalculateGrade(int mark)
        {
            if (mark >= 90) return "A";
            if (mark >= 80) return "B";
            if (mark >= 70) return "C";
            if (mark >= 60) return "D";
            if (mark >= 50) return "E";
            return "F"; // Fail
        }

        public async Task<bool> UpdatePublishGradebookAsync(int gradebookId, Gradebook.PublishGradebook publishStatus)
        {
            var grade = await _context.Gradebook.FindAsync(gradebookId);

            if (grade == null)
            {
                throw new KeyNotFoundException("Result not found");
            }

            grade.publishGradebook = publishStatus;
            _context.Gradebook.Update(grade);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<StudentResultGradeBook?> GetStudentGradeBook(int studentId, int examId)
        {
            var gradebook = await _context.Gradebook
                .Include(g => g.ExamTimeTable)
                .Where(g => g.ExamId == examId)
                .Select(g => new GetGradebookDTO
                {
                    GradebookId = g.GradebookId,
                    CertificateName = g.CertificateName,
                    ExamId = g.ExamId,
                    ExamName = g.ExamTimeTable.ExamName ?? "N/A",
                    ExamCenter = g.ExamCenter,
                    BodyText = g.BodyText,
                    FooterText = g.FooterText,
                    PrintingDate = g.PrintingDate,
                    ResultDate = g.ResultDate,
                    publishGradebook = g.publishGradebook,
                    BackgroundImage = g.BackgroundImage,
                })
                .FirstOrDefaultAsync();

            if (gradebook == null) return null; // Immediately check if gradebook is null

            try
            {
                var groupedResults = await _context.studentresults
                    .Include(sr => sr.students)
                        .ThenInclude(c => c.Class)
                            .ThenInclude(d => d.Divisions!)
                    .Include(sr => sr.results)
                        .ThenInclude(r => r.examTimeTable)
                            .ThenInclude(et => et.examsubjects)
                            .ThenInclude(s => s.subjects)
                    .Where(sr => sr.studentid == studentId && sr.results.examTimeTable.ExamID == examId)
                    .ToListAsync();

                if (!groupedResults.Any()) return null; // No results found

                var studentResults = groupedResults
                    .GroupBy(sr => new
                    {
                        sr.students.FirstName,
                        sr.students.MiddelName,
                        sr.students.LastName,
                        sr.students.RollNo,
                        ClassName = sr.students.Class?.Name ?? "N/A",
                        DivisionName = sr.students.Division?.Name ?? "N/A",
                        ExamName = sr.results.examTimeTable?.ExamName ?? "N/A"
                    })
                    .Select(g => new StudentResultDto
                    {
                        FirstName = g.Key.FirstName ?? "N/A",
                        MiddelName = g.Key.MiddelName ?? "N/A",
                        LastName = g.Key.LastName ?? "N/A",
                        RollNo = g.Key.RollNo ?? 0,
                        ClassName = g.Key.ClassName,
                        DivisionName = g.Key.DivisionName,
                        ExamName = g.Key.ExamName,
                        Results = g.Select(sr => new StudentMarkAndGradeDto
                        {
                            Mark = sr.Marks,
                            SubjectId = sr.results.subjectId,
                            Subject = sr.results.subjects?.Name ?? "N/A",
                            Remarks = sr.Teachercomment,
                            ExamMinimumMark = sr.results.examTimeTable.examsubjects?.Min(s => s.ExamMinimumMarks) ?? 0,
                            ExamTotalMark = sr.results.examTimeTable.examsubjects?.Max(s => s.ExamTotalMarks) ?? 0,
                            Grade = CalculateGrade(int.TryParse(sr.Marks, out var mark) ? (int?)mark : null)
                        }).ToList()
                    })
                    .ToList();

                return new StudentResultGradeBook
                {
                    Gradebook = gradebook,
                    StudentResults = studentResults
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error processing student gradebook: " + ex.Message, ex);
            }
        }


        // Grading logic
        private static string CalculateGrade(int? mark)
        {
            if (mark == null || mark < 0)
                return "Invalid";
            if (mark >= 90) return "A";
            if (mark >= 80) return "B";
            if (mark >= 70) return "C";
            if (mark >= 60) return "D";
            if (mark >= 50) return "E";
            return "F"; // Fail
        }

        public async Task<List<StudentDetailsDTO>> GetStudentsWithExamDetailsAsync(int gradebookId)
        {
            var gradebook = await _context.Gradebook
                .Include(g => g.ExamTimeTable)
                    .ThenInclude(e => e.examsubjects)
                .Include(g => g.ExamTimeTable)
                .ThenInclude(ec => ec.Class)
                    .ThenInclude(c => c.Students)
                        .ThenInclude(s => s.Division)
                .FirstOrDefaultAsync(g => g.GradebookId == gradebookId);

            if (gradebook == null)
                return null;
            var studentDetails = gradebook.ExamTimeTable.Class.Students
      .GroupBy(student => student.StudentId)
      .Select(group => group.First())
      .Select(student =>
      {
          var examSubject = gradebook.ExamTimeTable.examsubjects.FirstOrDefault();

          return new StudentDetailsDTO
          {
              StudentId = student.StudentId,
              StudentName = $"{student?.FirstName} {student?.LastName}",
              RollNo = student.RollNo,
              ClassName = student.Class?.Name ?? "Unknown",
              DivisionName = student.Division?.Name ?? "Unknown",
              ExamId = examSubject?.examId ?? 0,
              ExamName = gradebook.ExamTimeTable?.ExamName ?? "Unknown",
              ExamDate = examSubject?.ExamDate ?? default
          };
      }).ToList();

            return studentDetails;
        }


        public async Task<Gradebook?> GetGradebookByStudentIdAsync(int studentId)
        {
            var student = await _context.Students
               .Include(s => s.Class)
               .Include(s => s.Division)

               .FirstOrDefaultAsync(s => s.StudentId == studentId);
            var gradebook = await _context.Gradebook
                  .Include(g => g.ExamTimeTable)
                  .FirstOrDefaultAsync(g => g.ExamTimeTable != null && g.ExamTimeTable.classid == student.ClassId);

            return gradebook;
        }


    }

}
