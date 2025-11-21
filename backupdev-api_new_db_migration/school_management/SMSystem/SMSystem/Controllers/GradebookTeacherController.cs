
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuestPDF.Helpers;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ResultsDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;
using Humanizer.Localisation.NumberToWords;



namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class GradebookTeacherController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ResultInterface _resultInterface;
        private readonly ExamTimeTableInterface _examsInterface;
        private readonly ILogger<GradebookTeacherController> _logger;

        public GradebookTeacherController(ApplicationDbContext context, ResultInterface resultInterface, ExamTimeTableInterface examsInterface, ILogger<GradebookTeacherController> logger)
        {
            _context = context;
            _resultInterface = resultInterface;
            _examsInterface = examsInterface;
            _logger = logger;
        }
        [HttpGet("GetTeacherClassesDivisionsSubjects")]
        public async Task<IActionResult> GetTeacherClassesDivisionsSubjects(string teacherId)
        {
            var result = await _context.TeacherClasses
                .Where(tc => tc.TeacherId == teacherId)
                .Include(tc => tc.Class)  // Ensure Class is loaded
                .Include(tc => tc.Division) // Ensure Division is loaded
                .Select(tc => new
                {
                    ClassId = tc.ClassId,
                    ClassName = tc.Class.Name,
                    DivisionId = tc.DivisionId,
                    DivisionName = tc.Division.Name,
                    Subjects = _context.TeacherSubjects
                        .Where(ts => ts.TeacherId == teacherId)
                        .Join(_context.ClassAndSubjects,
                            ts => ts.subjectId,
                            cs => cs.SubjectId,
                            (ts, cs) => new
                            {
                                SubjectId = ts.subjectId,
                                SubjectName = ts.Subject.Name
                            }
                        )
                        .Distinct()
                        .ToList()
                })
                .ToListAsync();

            // Flatten response to avoid nested structure
            var flattenedResult = result
                .SelectMany(tc => tc.Subjects.Select(subject => new
                {
                    tc.ClassId,
                    tc.ClassName,
                    tc.DivisionId,
                    tc.DivisionName,
                    subject.SubjectId,
                    subject.SubjectName
                }))
                .Distinct()
                .ToList();

            if (!flattenedResult.Any())
            {
                return NotFound("No class, division, or subject assigned to this teacher.");
            }

            return Ok(flattenedResult);
        }

        [HttpPost("create-marks-for-subjects")]
        public async Task<IActionResult> CreateResults([FromBody] CreateresultsDTO createResultsDTO)
        {
            if (createResultsDTO == null)
                return BadRequest(new { message = "Invalid input data." });

            try
            {
                var result = await _resultInterface.CreateResultWithStudentMarksAsync(createResultsDTO);
                var resultDTO = result.ToGetresultsDTO(); // Assuming you have a mapper
                return Ok(resultDTO);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal Server Error", error = ex.Message });
            }
        }



        [HttpPut("update-result")]
        public async Task<IActionResult> UpdateResults([FromBody] UpdateStudentResultsDTO updateDTO)
        {
            if (updateDTO == null)
                return BadRequest(new { message = "Invalid input data." });

            try
            {
                var result = await _resultInterface.UpdateResultAsync(updateDTO);

                if (result == null)
                    return NotFound(new { Message = "Result record not found." });

                var resultDTO = result.ToGetresultsDTO(); // Assuming mapper is available
                return Ok(resultDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal Server Error", Error = ex.Message });
            }
        }



        [HttpGet("get-students-by-class-division{classId:int}/{divisionId:int}")]
        public async Task<IActionResult> GetStudentsByClassAndDivision(int classId, int divisionId)
        {
            // Fetch the students from the repository
            var students = await _resultInterface.GetStudentsByClassAndDivisionAsync(classId, divisionId);

            if (students == null || !students.Any())
                return NotFound(new { message = "No data found" });

            var studentallresponse = StudentDetailMapper.ToClassDivisionWithStudentsDTO(students);

            return Ok(studentallresponse);
        }
        [HttpGet("get-teacher-subject-by-class")]
        public async Task<IActionResult> GetSubjectsByTeacher([FromQuery] string teacherId, [FromQuery] int classId, [FromQuery] int divisionId)
        {
            var subjects = await _resultInterface.GetSubjectsByTeacherClassAsync(teacherId, classId, divisionId);

            if (subjects == null || subjects.Count == 0)
            {
                return NotFound("No subjects found for this teacher in the specified class and division.");
            }

            return Ok(subjects);
        }

        [HttpGet("GetGradesByExam/{examId}")]
        public async Task<IActionResult> GetGradesByExam(int examId)
        {
            var gradeMarks = await _resultInterface.GetGradesByExamIdAsync();

            if (gradeMarks == null || !gradeMarks.Any())
            {
                return NotFound(new { message = "No data found" });
            }

            var examGradeDto = GetgradeMapper.ToExamGradeDTO(gradeMarks);

            return Ok(examGradeDto);
        }
        [HttpPost("update-gradebook-status/{schoolId}/{academicYearId}/{examId}")]
        public async Task<IActionResult> UpdateGradebookStatus(
            int schoolId,
            int academicYearId,
            int examId,
            [FromQuery] bool status,
            [FromQuery] int? studentId = null)
        {
            var query = _context.studentresults
                .Include(sr => sr.results)
                .Where(sr => sr.results.SchoolId == schoolId
                          && sr.results.academicYearId == academicYearId
                          && sr.results.examTimeTable.ExamID == examId);

            if (studentId.HasValue)
            {
                query = query.Where(sr => sr.studentid == studentId.Value);
            }

            var studentResults = await query.ToListAsync();

            if (!studentResults.Any())
            {
                return NotFound(new { message = "No matching records found." });
            }

            foreach (var sr in studentResults)
            {
                sr.IsGradebookGenerated = status;
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = $"Gradebook status updated to {status}." });
        }


        [HttpGet("getmarks-of-all-subjects-by-class-division-exam{classId}/{divisionId}/{examTypeId}/{schoolId}/{academicyearId}")]
        public async Task<IActionResult> GetFilteredResults(int classId, int divisionId, int examTypeId, int schoolId, int academicyearId)
        {
            var results = await _resultInterface.GetFilteredResultsAsync(classId, divisionId, examTypeId, schoolId, academicyearId);
            var examTimeTable = await _examsInterface.GetExamsAsync();  // Get the exam timetable

            // Extract the examsubjects list from examTimeTable
            var examIds = results.Select(r => r.examtypeId).Distinct().ToList();
            var examTimeTables = await _examsInterface.GetExamsAsync2(examIds); // Same as in second API
            var examSubjects = examTimeTables.SelectMany(et => et.examsubjects).ToList();
            var grades = await _resultInterface.GetGradesByExamIdAsync();
            var studentSubmissions = await _context.StudentResultSubmission
                    .Where(srs => srs.classId == classId &&
                                  srs.divisionId == divisionId &&
                                  srs.AcademicYearId == academicyearId &&
                                  examIds.Contains(srs.ExamId))
                    .ToListAsync();
            var studentPublished = await _context.studentresultpublish
                    .Where(srs => srs.classId == classId &&
                                  srs.divisionId == divisionId &&
                                  srs.AcademicYearId == academicyearId &&
                                  examIds.Contains(srs.ExamId))
                    .ToListAsync();


            if (results == null || !results.Any())
            {
                return NotFound(new { message = "No data found" });
            }

            var resultDto = GetclassresultMapper.ToGetclassresult(results, examSubjects, grades, studentSubmissions, studentPublished);

            return Ok(resultDto);
        }

        [HttpGet("download-getmarks-of-all-subjects-by-class-division-exam/{classId}/{divisionId}/{examTypeId}/{schoolId}/{academicyearId}")]
        public async Task<IActionResult> DownloadFilteredResults(int classId, int divisionId, int examTypeId, int schoolId, int academicyearId, string format = "pdf")
        {
            var results = await _resultInterface.GetFilteredResultsAsync(classId, divisionId, examTypeId, schoolId, academicyearId);

            if (results == null || !results.Any())
                return NotFound(new { message = "No data found" });

            var examIds = results.Select(r => r.examtypeId).Distinct().ToList();
            var examTimeTables = await _examsInterface.GetExamsAsync2(examIds); // Same as in second API
            var examSubjects = examTimeTables.SelectMany(et => et.examsubjects).ToList();
            var grades = await _resultInterface.GetGradesByExamIdAsync();
            var studentSubmissions = await _context.StudentResultSubmission
                    .Where(srs => srs.classId == classId &&
                                  srs.divisionId == divisionId &&
                                  srs.AcademicYearId == academicyearId &&
                                  examIds.Contains(srs.ExamId))
                    .ToListAsync();
            var studentPublished = await _context.studentresultpublish
                    .Where(srs => srs.classId == classId &&
                                  srs.divisionId == divisionId &&
                                  srs.AcademicYearId == academicyearId &&
                                  examIds.Contains(srs.ExamId))
                    .ToListAsync();

            var resultDto = GetclassresultMapper.ToGetclassresult(results, examSubjects, grades, studentSubmissions, studentPublished);

            if (format.ToLower() == "json")
                return Ok(resultDto);

            byte[] pdfBytes = GenerateClassDivisionMarksPdf(resultDto);
            return File(pdfBytes, "application/pdf", $"ClassDivisionMarksReport_{classId}_{divisionId}.pdf");
        }

        private byte[] GenerateClassDivisionMarksPdf(Getclassresult resultDto)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header()
                        .AlignCenter()
                        .Text($"Class & Division Marks Report - {resultDto.AcademicYear}")
                        .FontSize(16)
                        .SemiBold();

                    page.Content().Column(col =>
                    {
                        col.Item().Text($"School: {resultDto.SchoolName}");
                        col.Item().Text($"Class: {resultDto.ClassName}, Division: {resultDto.DivisionName}");

                        foreach (var student in resultDto.Students)
                        {
                            col.Item().PaddingTop(15).Text($"Student: {student.StudentName} (Roll No: {student.RollNo})")
                                .FontSize(13).SemiBold();

                            foreach (var exam in student.Exams)
                            {
                                col.Item().PaddingTop(10).Text($"Exam: {exam.ExamName}").FontSize(12).Bold();

                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(); // Subject
                                        columns.RelativeColumn(); // Marks Obtained
                                        columns.RelativeColumn(); // Grade
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Subject").Bold();
                                        header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Marks Obtained").Bold();
                                        header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Grade").Bold();
                                    });

                                    foreach (var subject in exam.Subjects)
                                    {
                                        int written = ParseMark(subject.WrittenMarks);
                                        int practical = ParseMark(subject.PracticalMarks);
                                        int internalM = ParseMark(subject.InternalMarks);
                                        int viva = ParseMark(subject.VivaMarks);

                                        int totalObtained = written + practical + internalM + viva;

                                        table.Cell().Padding(5).Text(subject.SubjectName);
                                        table.Cell().Padding(5).Text(totalObtained.ToString());
                                        table.Cell().Padding(5).Text(subject.Grade);
                                    }

                                });
                            }
                        }
                    });
                });
            }).GeneratePdf();
        }



        [HttpGet("gradebook/{teacherId}/{studentId}/{examId}/")]
        public async Task<IActionResult> GetGradebookForStudent(string teacherId,
                int studentId,
                int examId
        )
        {
            try
            {
                var result = await _resultInterface.GetGradebookForStudentAsync(teacherId, studentId, examId);

                if (result == null)
                {
                    return NotFound(new { message = "No data found" });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                // Log the exception and return a generic error response
                // You might use a more sophisticated logging and error handling strategy
                return StatusCode(500, new { message = ex.Message });
            }
        }
        //[HttpPut("update-publish-status/{resultId}")]
        //public async Task<IActionResult> UpdatePublishStatus(int resultId, [FromBody] ResultPublishStatusDto publishStatusDto)
        //{
        //    try
        //    {
        //        var status = (Result.PublishExam)Enum.Parse(typeof(Result.PublishExam), publishStatusDto.PublishStatus, true);

        //        var updated = await _resultInterface.UpdatePublishStatusAsync(resultId, status);

        //        if (!updated)
        //        {
        //            return NotFound(new { message = "Result not found." });
        //        }

        //        return Ok(new { message = $"Publish status updated to {status} successfully." });
        //    }
        //    catch (KeyNotFoundException ex)
        //    {
        //        return NotFound(new { message = ex.Message });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = ex.Message });
        //    }
        //}

        [HttpGet("get-student-marks-by-subject/{classId}/{divisionId}/{examTypeId}/{subjectId}/{academicyearId}")]
        public async Task<IActionResult> GetStudentMarksBySubject(int classId, int divisionId, int examTypeId, int subjectId, int academicyearId)
        {
            var studentMarks = await _resultInterface.GetSubjectMarksForStudentsAsync(classId, divisionId, examTypeId, subjectId, academicyearId);

            if (studentMarks == null || !studentMarks.Any())
            {
                return NotFound(new { message = "No data found for this subject in the specified class, division, and exam type." });
            }

            return Ok(studentMarks);
        }
        //[HttpPut("update-student-marks")]
        //public async Task<IActionResult> UpdateStudentMarks([FromBody] UpdateStudentMarksDTO updateStudentMarksDTO)
        //{
        //    try
        //    {
        //        var updatedStudentResult = await _resultInterface.UpdateStudentMarksAsync(updateStudentMarksDTO);
        //        return Ok(updatedStudentResult); // Return the updated result if needed
        //    }
        //    catch (KeyNotFoundException ex)
        //    {
        //        return NotFound(new { Message = ex.Message });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { Message = "An error occurred while updating marks.", Details = ex.Message });
        //    }
        //}


        [HttpGet("top-performers")]
        public async Task<IActionResult> GetToppersByClassDivision(int schoolId)
        {
            // 1. Get latest published result
            var latestPublished = await _context.studentresultpublish
                .Where(p => p.IsPublished)
                .OrderByDescending(p => p.PublishedDate)
                .FirstOrDefaultAsync();

            if (latestPublished == null)
                return NotFound("No published results found.");

            // 2. Get all published class/division pairs for this Exam and AcademicYear
            var publishedKeys = await _context.studentresultpublish
                .Where(p => p.IsPublished &&
                            p.ExamId == latestPublished.ExamId &&
                            p.AcademicYearId == latestPublished.AcademicYearId)
                .Select(p => new { p.classId, p.divisionId })
                .ToListAsync();

            if (!publishedKeys.Any())
                return NotFound("No published results found for the latest published exam.");

            // 3. Get all results for the published exam
            var results = await _context.results
                .Where(r => r.examtypeId == latestPublished.ExamId &&
                            r.academicYearId == latestPublished.AcademicYearId &&
                            r.SchoolId == schoolId)
                .Include(r => r.studentsresults)
                    .ThenInclude(sr => sr.students)
                        .ThenInclude(s => s.Class)
                .Include(r => r.studentsresults)
                    .ThenInclude(sr => sr.students)
                        .ThenInclude(s => s.Division)
                .ToListAsync();

            // 4. Filter student results by published keys
            var filteredStudentResults = results
                .Where(r => publishedKeys.Any(pk => pk.classId == r.classId && pk.divisionId == r.divisionId))
                .SelectMany(r => r.studentsresults.Select(sr => new
                {
                    r.classId,
                    r.divisionId,
                    sr.studentid,
                    sr.students.AdmissionPrefix,
                    sr.students.AdmissionNumber,
                    classname = sr.students.Class.Name,
                    divisionName = sr.students.Division.Name,
                    studentName = $"{sr.students.FirstName} " +
                      $"{(string.IsNullOrEmpty(sr.students.MiddelName) ? "" : sr.students.MiddelName + " ")}" +
                      $"{sr.students.LastName}",
                    studentimage = sr.students.ProfileImageName,
                    totalMarks = SumMarks(sr.WrittenMarks, sr.PracticalMarks, sr.InternalMarks, sr.VivaMarks)
                }))
                .ToList();

            // 5. Aggregate total marks per student
            var studentTotals = filteredStudentResults
                .GroupBy(sr => new
                {
                    sr.classId,
                    sr.divisionId,
                    sr.studentid,
                    sr.classname,
                    sr.divisionName,
                    sr.studentName,
                    sr.studentimage,
                    sr.AdmissionPrefix,
                    sr.AdmissionNumber
                })
                .Select(g => new
                {
                    g.Key.classId,
                    g.Key.divisionId,
                    g.Key.studentid,
                    classname = g.Key.classname,
                    divisionName = g.Key.divisionName,
                    studentName = g.Key.studentName,
                    studentimage = g.Key.studentimage,
                    admissionPrefix = g.Key.AdmissionPrefix,
                    admissionNumber = g.Key.AdmissionNumber,
                    totalMarks = g.Sum(x => x.totalMarks)
                })
                .ToList();

            // 6. Rank and select top performer per class/division
            var toppers = studentTotals
                .GroupBy(x => new { x.classId, x.divisionId })
                .Select(g => g
                    .OrderByDescending(x => x.totalMarks)
                    .Select((student, index) => new
                    {
                        student.classId,
                        student.divisionId,
                        student.studentid,
                        student.admissionPrefix,
                        student.admissionNumber,
                        student.classname,
                        student.divisionName,
                        student.studentName,
                        student.studentimage,
                        student.totalMarks,
                        Rank = index + 1
                    })
                    .First()) // Only top student per class/division
                .ToList();

            return Ok(toppers);
        }

        // Helper method to safely parse and sum marks

        // ✅ Helper function to safely sum string marks
        private int SumMarks(params string[]? marks)
        {
            int total = 0;
            foreach (var m in marks)
            {
                if (int.TryParse(m, out int val))
                    total += val;
            }
            return total;
        }


        [HttpGet("getmarks-of-all-subjects-by-student/{studentId}/{schoolId}/{academicyearId}")]
        public async Task<IActionResult> GetFilteredResultsByStudent(int studentId, int schoolId, int academicyearId)
        {
            // Fetch results for the student
            var results = await _resultInterface.GetFilteredResultsByStudentAsync(studentId, schoolId, academicyearId);

            if (results == null || !results.Any())
            {
                return NotFound(new { message = "No data found" });
            }

            // Get all distinct exam IDs from the results
            var examIds = results.Select(r => r.examtypeId).Distinct().ToList();
            var examTimeTables = await _examsInterface.GetExamsAsync2(examIds); // Get all related exams
            // Extract exam subjects for all exams
            var examSubjects = examTimeTables.SelectMany(et => et.examsubjects).ToList();

            // Fetch grades (assuming grades are based on the first exam)
            var grades = await _resultInterface.GetGradesByExamIdAsync();

            // Log to verify data
            Console.WriteLine($"ExamIDs: {string.Join(", ", examIds)}");
            Console.WriteLine($"ExamSubjects Count: {examSubjects.Count()}");

            foreach (var es in examSubjects)
            {
                Console.WriteLine($"ExamSubject -> ExamId: {es.examId}, SubjectId: {es.SubjectId}, ExamTotalMarks: {es.ExamTotalMarks}");
            }

            // Map the results to DTO
            var resultDto = Resultmapper.ToGetclassresult(results, examSubjects, grades);

            return Ok(resultDto);
        }

        [HttpGet("getmarks-of-all-subjects-by-students/{studentId}/{schoolId}/{academicyearId}")]
        public async Task<IActionResult> GetFilteredResultsByStudentWithExam(
    int studentId,
    int schoolId,
    int academicyearId,
    [FromQuery] int? examId = null)

        {
            var results = await _resultInterface.GetFilteredResultsByStudentAsync(studentId, schoolId, academicyearId, examId);

            if (results == null || !results.Any())
            {
                return NotFound(new { message = "No data found" });
            }

            var examSubjects = new List<Examsubjects>();
            var grades = new List<GradeMark>();

            if (examId.HasValue)
            {
                var examTimeTables = await _examsInterface.GetExamsAsync2(new List<int> { examId.Value });
                examSubjects = examTimeTables.SelectMany(et => et.examsubjects).ToList();
                grades = await _resultInterface.GetGradesByExamIdAsync();
            }

            var resultDto = Resultmapper.ToGetclassresult(results, examSubjects, grades);

            return Ok(resultDto);
        }




        [HttpGet("download-getmarks-of-all-subjects-by-student/{studentId}/{schoolId}/{academicyearId}")]
        public async Task<IActionResult> GetFilteredResultsByStudent2(int studentId, int schoolId, int academicyearId, int? examId = null, string format = "pdf")
        {
            var results = await _resultInterface.GetFilteredResultsByStudentAsync(studentId, schoolId, academicyearId);

            if (results == null || !results.Any())
            {
                return NotFound(new { message = "No data found" });
            }

            // Get only the exam records that match the provided Exam ID
            if (examId.HasValue)
            {
                results = results.Where(r => r.examTimeTable.ExamID == examId.Value).ToList();
            }

            if (!results.Any()) // No matching records after filtering
            {
                return NotFound(new { message = "No data found for the specified Exam ID." });
            }

            // Get the corresponding exam type IDs
            var examIds = results.Select(r => r.examtypeId).Distinct().ToList();
            var examTimeTables = await _examsInterface.GetExamsAsync2(examIds);

            // Get exam subjects strictly related to the filtered results
            var examSubjects = examTimeTables
                .SelectMany(et => et.examsubjects)
                .Where(es => examId == null || es.examId == examId.Value)
                .ToList();

            // Fetch grades for the selected exam
            var grades = await _resultInterface.GetGradesByExamIdAsync();

            // Map the results
            var resultDto = Resultmapper.ToGetclassresult(results, examSubjects, grades);

            if (format.ToLower() == "json")
            {
                return Ok(resultDto);
            }

            byte[] pdfBytes = GenerateStudentMarksPdf(resultDto);
            return File(pdfBytes, "application/pdf", "StudentMarksReport.pdf");
        }

        private int ParseMark(string? mark)
        {
            if (string.IsNullOrWhiteSpace(mark) || mark.Trim().ToUpper() == "N/A")
                return 0;

            return int.TryParse(mark, out int value) ? value : 0;
        }


        private byte[] GenerateStudentMarksPdf(Getclassresult resultDto)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    // Header with Logo and School Info
                    page.Header().Row(row =>
                    {
                        if (!string.IsNullOrEmpty(resultDto.SchoolLogoPath))
                        {
                            row.RelativeColumn(1).Height(60).Image(resultDto.SchoolLogoPath);
                        }

                        row.RelativeColumn(4).Column(col =>
                        {
                            col.Item().Text(resultDto.SchoolName).FontSize(18).Bold().FontColor(Colors.Teal.Darken2);
                            col.Item().Text($"{resultDto.SchoolAddress}, {resultDto.SchoolPincode}").FontSize(10);
                            col.Item().Text($"Phone: {resultDto.SchoolPhone}   Email: {resultDto.SchoolEmail}").FontSize(10);
                        });
                    });

                    page.Content().Column(col =>
                    {
                        // Report Title
                        col.Item().PaddingTop(15).AlignCenter()
                           .Text($"Students Marks Report - {resultDto.AcademicYear}")
                           .FontSize(14).Bold().FontColor(Colors.Orange.Darken2);

                        foreach (var student in resultDto.Students)
                        {
                            // Student Info
                            col.Item().PaddingTop(10).Text($"Student Name: {student.StudentName}");
                            col.Item().Text($"Roll Number: {student.RollNo}");
                            col.Item().Text($"Class: {resultDto.ClassName}-{resultDto.DivisionName}");

                            foreach (var exam in student.Exams)
                            {
                                // Exam Info
                                col.Item().PaddingTop(10).Text($"Exam: {exam.ExamName}").Bold().FontSize(13);

                                // Subject Marks Table
                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(); // Subject
                                        columns.ConstantColumn(50); // Written
                                        columns.ConstantColumn(50); // Internal
                                        columns.ConstantColumn(50); // Practical
                                        columns.ConstantColumn(50); // Viva
                                        columns.ConstantColumn(60); // Total
                                        columns.ConstantColumn(60); // Grade
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Subject").Bold();
                                        header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Written").Bold();
                                        header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Internal").Bold();
                                        header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Practical").Bold();
                                        header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Viva").Bold();
                                        header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Total").Bold();
                                        header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Grade").Bold();
                                    });

                                    foreach (var subject in exam.Subjects)
                                    {
                                        int written = ParseMark(subject.WrittenMarks);
                                        int internalM = ParseMark(subject.InternalMarks);
                                        int practical = ParseMark(subject.PracticalMarks);
                                        int viva = ParseMark(subject.VivaMarks);
                                        int total = written + internalM + practical + viva;

                                        table.Cell().Padding(2).Text(subject.SubjectName);
                                        table.Cell().Padding(2).Text(written.ToString());
                                        table.Cell().Padding(2).Text(internalM.ToString());
                                        table.Cell().Padding(2).Text(practical.ToString());
                                        table.Cell().Padding(2).Text(viva.ToString());
                                        table.Cell().Padding(2).Text(total.ToString());
                                        table.Cell().Padding(2).Text(subject.Grade ?? "No Grade");
                                    }
                                });

                                // Final Summary Table
                                col.Item().PaddingTop(10).Table(summary =>
                                {
                                    summary.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(); // Overall Grade
                                        columns.RelativeColumn(); // Total Marks
                                        columns.RelativeColumn(); // Marks in Words
                                    });

                                    summary.Header(header =>
                                    {
                                        header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Overall Grade").Bold();
                                        header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Total Mark").Bold();
                                        header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Total Mark in Word").Bold();
                                    });

                                    summary.Cell().Padding(2).Text(exam.OverallGrade ?? "-");
                                    summary.Cell().Padding(2).Text($"{exam.TotalMarks}/{exam.TotalMaximimMarks}");
                                    summary.Cell().Padding(2).Text(NumberToWordsConverter.Convert(exam.TotalMarks));
                                });
                            }
                        }
                    });

                });
            }).GeneratePdf();
        }
        public static class NumberToWordsConverter
        {
            private static readonly string[] Units = {
        "Zero", "One", "Two", "Three", "Four", "Five", "Six",
        "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve",
        "Thirteen", "Fourteen", "Fifteen", "Sixteen",
        "Seventeen", "Eighteen", "Nineteen"
    };

            private static readonly string[] Tens = {
        "", "", "Twenty", "Thirty", "Forty", "Fifty",
        "Sixty", "Seventy", "Eighty", "Ninety"
    };

            public static string Convert(int number)
            {
                if (number == 0)
                    return "Zero";

                if (number < 0)
                    return "Minus " + Convert(-number);

                string words = "";

                if ((number / 1000000) > 0)
                {
                    words += Convert(number / 1000000) + " Million ";
                    number %= 1000000;
                }

                if ((number / 1000) > 0)
                {
                    words += Convert(number / 1000) + " Thousand ";
                    number %= 1000;
                }

                if ((number / 100) > 0)
                {
                    words += Convert(number / 100) + " Hundred ";
                    number %= 100;
                }

                if (number > 0)
                {
                    if (words != "")
                        words += "and ";

                    if (number < 20)
                        words += Units[number];
                    else
                    {
                        words += Tens[number / 10];
                        if ((number % 10) > 0)
                            words += "-" + Units[number % 10];
                    }
                }

                return words.Trim();
            }
        }

        [HttpPost("publish-result")]
        public async Task<IActionResult> PublishResult([FromBody] ResultPublishStatusDto dto)
        {
            var result = await _resultInterface.PublishResultAsync(dto);
            if (result == null)
            {
                return BadRequest(new
                {
                    Message = "Cannot publish result. No matching result records found."
                });
            }

            return Ok(new
            {
                Message = "Result published successfully",
                Data = new
                {
                    result.publishId,
                    result.classId,
                    result.divisionId,
                    result.ExamId,
                    result.AcademicYearId,
                    result.PublishedDate,
                    result.IsPublished
                }
            });
        }


        [HttpPost("bulk-publish-result")]
        public async Task<IActionResult> BulkPublishResult([FromBody] BulkResultPublishDto dto)
        {
            var results = await _resultInterface.BulkPublishResultAsync(dto);
            if (results == null || results.Count == 0)
            {
                return BadRequest(new
                {
                    Message = "Cannot publish result. No matching result records found for the exam id."
                });
            }
            return Ok(new
            {
                Message = $"{results.Count} result(s) published successfully",
                Data = results.Select(r => new
                {
                    r.publishId,
                    r.classId,
                    r.divisionId,
                    r.ExamId,
                    r.AcademicYearId,
                    r.PublishedDate,
                    r.IsPublished
                })
            });
        }


        [HttpPost("Submit-Result")]
        public async Task<IActionResult> SubmitResult([FromBody] SubmissionStatusUpdateDTO dto)
        {
            var result = await _resultInterface.SubmitResultAsync(dto);
            return Ok(new
            {
                Message = "Result published successfully",
                Data = result
            });
        }
        [HttpGet("subject-performance")]
        public async Task<IActionResult> GetSubjectPerformance(
    [FromQuery] string teacherId,
    [FromQuery] int classId,
    [FromQuery] int divisionId,
    [FromQuery] int subjectId,     // ← changed
    [FromQuery] int schoolId,
    [FromQuery] int month,
    [FromQuery] int year)
        {
            var result = await _resultInterface.GetSubjectPerformanceAsync(
                teacherId, classId, divisionId, subjectId, schoolId, month, year);  // ← pass int

            if (result == null) return NotFound("No data found.");
            return Ok(result);
        }

        [HttpGet("dashboard/subject-performance")]
        public async Task<IActionResult> GetDashboardSubjectPerformance(
    [FromQuery] string teacherId,
    [FromQuery] int classId,
    [FromQuery] int divisionId,
    [FromQuery] int subjectId,
    [FromQuery] int schoolId,
    [FromQuery] int month,
    [FromQuery] int year)
        {
            var result = await _resultInterface.GetDashboardSubjectPerformanceAsync(
                teacherId, classId, divisionId, subjectId, schoolId, month, year);

            if (result is null) return NotFound("No data found.");
            return Ok(result);
        }





        [HttpGet("top-performers-by-class-latest-published/{schoolId:int}")]
        public async Task<IActionResult> GetTop3RanksByClass_LatestPublished(int schoolId)
        {
            // 0) Pull only minimal publish rows once (server -> memory). This avoids EF translation gotchas.
            var publishRows = await _context.studentresultpublish
                .AsNoTracking()
                .Where(p => p.IsPublished /* && p.SchoolId == schoolId */)
                .Select(p => new
                {
                    p.classId,
                    p.divisionId,
                    p.ExamId,
                    p.AcademicYearId,
                    p.PublishedDate
                })
                .ToListAsync();

            if (publishRows.Count == 0)
                return NotFound("No published results found for any class.");

            // 1) Latest published exam per CLASS (client-side: safe & simple)
            var latestPublishPerClass = publishRows
                .GroupBy(p => p.classId)
                .Select(g => g.OrderByDescending(x => x.PublishedDate).First())
                .ToList();

            if (latestPublishPerClass.Count == 0)
                return NotFound("No latest published rows could be resolved per class.");

            // Lookup: classId -> (ExamId, AcademicYearId)
            var latestMap = latestPublishPerClass
                .ToDictionary(
                    x => x.classId,
                    x => (ExamId: x.ExamId, AcademicYearId: x.AcademicYearId)
                );

            var classIds = latestMap.Keys.ToList();

            // 2) For each class, collect published divisions for that class's latest published (ExamId, Year)
            var publishedDivisionsForLatest = new HashSet<(int classId, int divisionId)>(
                publishRows
                    .Where(p =>
                        latestMap.TryGetValue(p.classId, out var k) &&
                        k.ExamId == p.ExamId &&
                        k.AcademicYearId == p.AcademicYearId)
                    .Select(p => (p.classId, p.divisionId))
            );

            if (publishedDivisionsForLatest.Count == 0)
                return NotFound("No published divisions for the latest published exam per class.");

            // 3) Load results for those classes in this school.
            //    We'll filter to (class, latest exam/year) in memory to keep EF queries simple & reliable.
            var results = await _context.results
                .AsNoTracking()
                .Where(r => r.SchoolId == schoolId && classIds.Contains(r.classId))
                .Include(r => r.studentsresults)
                    .ThenInclude(sr => sr.students)
                        .ThenInclude(s => s.Class)
                .Include(r => r.studentsresults)
                    .ThenInclude(sr => sr.students)
                        .ThenInclude(s => s.Division)
                .ToListAsync();

            // Keep only rows that match latest (ExamId, Year) per class and divisions that were published
            var filteredResults = results.Where(r =>
                latestMap.TryGetValue(r.classId, out var k) &&
                r.examtypeId == k.ExamId &&
                r.academicYearId == k.AcademicYearId &&
                publishedDivisionsForLatest.Contains((r.classId, r.divisionId)));

            // 4) Flatten students and compute total marks
            var flat = filteredResults
                .SelectMany(r => r.studentsresults.Select(sr => new
                {
                    r.classId,
                    ClassName = sr.students.Class?.Name ?? "N/A",

                    sr.studentid,
                    StudentName = $"{sr.students.FirstName} " +
                                  $"{(string.IsNullOrWhiteSpace(sr.students.MiddelName) ? "" : sr.students.MiddelName + " ")}" +
                                  $"{sr.students.LastName}".Trim(),
                    StudentImage = sr.students.ProfileImageName,
                    AdmissionPrefix = sr.students.AdmissionPrefix,
                    AdmissionNumber = sr.students.AdmissionNumber,

                    TotalMarksComponent = SumMarks(sr.WrittenMarks, sr.PracticalMarks, sr.InternalMarks, sr.VivaMarks)
                }))
                .ToList();

            if (!flat.Any())
                return NotFound("No student results found for the latest published exams.");

            // 5) Aggregate totals per student within class
            var totalsPerStudent = flat
                .GroupBy(x => new
                {
                    x.classId,
                    x.ClassName,
                    x.studentid,
                    x.StudentName,
                    x.StudentImage,
                    x.AdmissionPrefix,
                    x.AdmissionNumber
                })
                .Select(g => new
                {
                    g.Key.classId,
                    g.Key.ClassName,
                    g.Key.studentid,
                    g.Key.StudentName,
                    g.Key.StudentImage,
                    g.Key.AdmissionPrefix,
                    g.Key.AdmissionNumber,
                    TotalMarks = g.Sum(i => i.TotalMarksComponent)
                })
                .ToList();

            if (totalsPerStudent.Count == 0)
                return NotFound("No totals could be computed.");

            // 6) Top THREE RANKS per class (WITH TIES):
            //    Rank by distinct scores: 1st = highest score band, 2nd = next, 3rd = next.
            var byClass = totalsPerStudent
                .GroupBy(s => new { s.classId, s.ClassName })
                .Select(g =>
                {
                    var scoreBands = g.GroupBy(s => s.TotalMarks)
                                      .OrderByDescending(b => b.Key)
                                      .Take(3)
                                      .ToList();

                    var ranked = scoreBands
                        .SelectMany((band, idx) => band.Select(s => new
                        {
                            s.classId,
                            classname = s.ClassName,
                            s.studentid,
                            s.AdmissionPrefix,
                            s.AdmissionNumber,
                            studentName = s.StudentName,
                            studentimage = s.StudentImage,
                            totalMarks = s.TotalMarks,
                            Rank = idx + 1
                        }))
                        .ToList();

                    return ranked;
                })
                .Where(list => list.Count > 0)
                .ToList();

            // Flatten to a single array. If you want grouped-by-class, return Ok(byClass) instead.
            // Define your desired class ordering:
            var classOrder = new[]
            {
    "LKG", "UKG",
    "1", "2", "3", "4", "5",
    "6", "7", "8", "9", "10", "11", "12"
    // add/adjust to match your exact names (e.g., "I","II","III" or "Std 1", etc.)
};

            var classIndex = classOrder
                .Select((name, idx) => new { name, idx })
                .ToDictionary(x => x.name, x => x.idx, StringComparer.OrdinalIgnoreCase);

            int ClassRank(string? name) =>
                (name != null && classIndex.TryGetValue(name, out var i)) ? i : int.MaxValue;

            // Flatten and order:
            //  1) Rank (1 first, then 2, then 3)
            //  2) Custom class order (LKG, UKG, Class 1, ...)
            //  3) Higher total marks first (tie-breaker)
            //  4) Student name (final tie-breaker, optional)
            var response = byClass
                .SelectMany(x => x)
                .OrderBy(x => x.Rank)
                .ThenBy(x => ClassRank(x.classname))
                .ThenByDescending(x => x.totalMarks)
                .ThenBy(x => x.studentName)
                .ToList();

            return Ok(response);

        }



    }
}
