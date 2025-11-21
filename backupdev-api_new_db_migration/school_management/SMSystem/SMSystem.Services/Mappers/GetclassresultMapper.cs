using SMSystem.Entity.ModelDTO.ResultsDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class GetclassresultMapper
    {
        public static Getclassresult ToGetclassresult(IEnumerable<Result> results, IEnumerable<Examsubjects> examSubjects, IEnumerable<GradeMark> gradeMarks, List<StudentResultSubmission> studentSubmissions, List<StudentResultPublish> studentPublished)
        {
            var firstResult = results.FirstOrDefault();
            if (firstResult == null)
            {
                return null;
            }

            return new Getclassresult
            {
                AcademicYear = $"{firstResult.AcademicYear.StartDate.Year}-{firstResult.AcademicYear.EndDate.Year}",
                SchoolName = firstResult.AcademicYear.School.SchoolName,
                SchoolId = firstResult.SchoolId,
                ResultId = firstResult.ResultId,
                ClassName = firstResult.Class.Name,
                DivisionName = firstResult.divisions.Name,
                Students = results
                    .SelectMany(r => r.studentsresults)
                    .GroupBy(sr => sr.studentid)
                    .Select(g => new StudentDTO
                    {
                        StudentId = g.Key,
                        AdmissionPrefix = g.First().students.AdmissionPrefix,
                        AdmissionNumber = g.First().students.AdmissionNumber,
                        ProfileImageName = g.First().students.ProfileImageName,
                        StudentName = $"{g.First().students.FirstName} " +
                                      $"{(string.IsNullOrWhiteSpace(g.First().students.MiddelName) ? "" : g.First().students.MiddelName + " ")}" +
                                      $"{g.First().students.LastName}",
                        RollNo = g.First().students.RollNo,
                        Gender=g.First().students.Gender.ToString(),
                        Exams = g.GroupBy(s => s.results.examtypeId)
                            .Select(examGroup =>
                            {
                                var examId = examGroup.Key;

                                return new ExamSubjectDTO
                                {
                                    ExamTypeId = examId,
                                    ExamName = examGroup.First().results.examTimeTable.ExamName,
                                    Examfromdate = examGroup.First().results.examTimeTable.fromdate,
                                    Examtodate = examGroup.First().results.examTimeTable.todate,
                                    IsSubmitted = studentSubmissions
                                        .FirstOrDefault(ss => ss.ExamId == examId &&
                                                              ss.classId == firstResult.classId &&
                                                              ss.divisionId == firstResult.divisionId &&
                                                              ss.AcademicYearId == firstResult.academicYearId)
                                        ?.IsSubmitted ?? false,
                                    IsPublished = studentPublished
                                        .FirstOrDefault(ss => ss.ExamId == examId &&
                                                              ss.classId == firstResult.classId &&
                                                              ss.divisionId == firstResult.divisionId &&
                                                              ss.AcademicYearId == firstResult.academicYearId)
                                        ?.IsPublished ?? false,



                                    // Combine subject marks by SubjectName, not SubjectId
                                    Subjects = examGroup
                                        .GroupBy(s => s.results.subjects.Name)
                                        .Select(subjectGroup =>
                                        {
                                            var subjectName = subjectGroup.Key;
                                            var allSubjectResults = subjectGroup.ToList();

                                            var totalWritten = allSubjectResults.Sum(sr => ParseMarks(sr.WrittenMarks));
                                            var totalPractical = allSubjectResults.Sum(sr => ParseMarks(sr.PracticalMarks));
                                            var totalInternal = allSubjectResults.Sum(sr => ParseMarks(sr.InternalMarks));
                                            var totalViva = allSubjectResults.Sum(sr => ParseMarks(sr.VivaMarks));

                                            var totalSubjectMark = totalWritten + totalPractical + totalInternal + totalViva;

                                            var examSubjectMatches = examSubjects
                                                .Where(es => es.examId == examId && es.subjects.Name == subjectName)
                                                .ToList();

                                            int totalMaxMarks = examSubjectMatches.Sum(es => es.ExamTotalMarks ?? 0);
                                            int totalMinMarks = examSubjectMatches.Sum(es => es.ExamMinimumMarks ?? 0);

                                            string grade = allSubjectResults.FirstOrDefault()?.Grade;
                                            bool isGradebookGenerated = allSubjectResults.Any(sr => sr.IsGradebookGenerated == true);

                                            string resultStatus;
                                            if (totalWritten == 0 && totalPractical == 0 && totalInternal == 0 && totalViva == 0)
                                                resultStatus = "Absent";
                                            else
                                                resultStatus = totalSubjectMark >= totalMinMarks ? "Pass" : "Fail";

                                            return new SubjectMarkDTO
                                            {
                                                SubjectName = subjectName,
                                                ExamMaximimMarks = totalMaxMarks,
                                                WrittenMarks = totalWritten.ToString(),
                                                PracticalMarks = allSubjectResults.All(sr => string.IsNullOrWhiteSpace(sr.PracticalMarks))
                                                    ? null
                                                    : totalPractical.ToString(),
                                                InternalMarks = totalInternal.ToString(),
                                                VivaMarks = totalViva.ToString(),
                                                TotalSubjectMark = totalSubjectMark,
                                                Grade = grade,
                                                ResultStatus = resultStatus,
                                                IsGradebookGenerated = isGradebookGenerated
                                            };
                                        }).ToList(),

                                    // Total marks for this exam (across subjects grouped by name)
                                    TotalMarks = examGroup.Sum(sr =>
                                        ParseMarks(sr.WrittenMarks) +
                                        ParseMarks(sr.PracticalMarks) +
                                        ParseMarks(sr.InternalMarks) +
                                        ParseMarks(sr.VivaMarks)
                                    ),

                                    // Total maximum marks (sum of all ExamTotalMarks for this exam)
                                    TotalMaximimMarks = examSubjects
                                        .Where(es => es.examId == examId)
                                        .GroupBy(es => es.subjects.Name)
                                        .Sum(g => g.Sum(es => es.ExamTotalMarks ?? 0)),
                                    OverallGrade = GetOverallGrade(
                                            examGroup.Sum(sr =>
                                                ParseMarks(sr.WrittenMarks) +
                                                ParseMarks(sr.PracticalMarks) +
                                                ParseMarks(sr.InternalMarks) +
                                                ParseMarks(sr.VivaMarks)
                                            ),
                                            examSubjects
                                                .Where(es => es.examId == examId)
                                                .GroupBy(es => es.subjects.Name)
                                                .Sum(g => g.Sum(es => es.ExamTotalMarks ?? 0)),
                                            gradeMarks
                                        )

                                };
                            }).ToList()
                    }).ToList()
            };
        }

        private static int ParseMarks(string marks)
        {
            return decimal.TryParse(marks, out var result) ? (int)Math.Round(result) : 0;
        }

        private static string GetOverallGrade(int obtainedMarks, int maxMarks, IEnumerable<GradeMark> gradeMarks)
        {
            if (maxMarks == 0)
                return "N/A";

            var percentage = (obtainedMarks * 100.0) / maxMarks;

            var matchingGrade = gradeMarks
                .FirstOrDefault(g => percentage >= g.PercentageFrom && percentage <= g.PercentageUpto);

            return matchingGrade?.GradeName ?? "N/A";
        }

        private static string GetGrade(int marks, IEnumerable<GradeMark> gradeMarks)
        {
            var grade = gradeMarks.FirstOrDefault(gm => gm.PercentageFrom <= marks && gm.PercentageUpto >= marks);
            return grade?.GradeName ?? "No Grade";
        }
        private static string CalculateOverallGrade(IEnumerable<Result> results, IEnumerable<Examsubjects> examSubjects, IEnumerable<GradeMark> gradeMarks)
        {
            var totalObtained = results
                .SelectMany(r => r.studentsresults)
                .Sum(sr => ParseMarks(sr.WrittenMarks) + ParseMarks(sr.PracticalMarks) + ParseMarks(sr.InternalMarks) + ParseMarks(sr.VivaMarks));

            var examIds = results.Select(r => r.examtypeId).Distinct();

            var totalMax = examSubjects
                .Where(es => examIds.Contains(es.examId))
                .Sum(es => es.ExamTotalMarks ?? 0);

            if (totalMax == 0)
                return "No Grade";

            int percentage = (int)Math.Round((double)totalObtained * 100 / totalMax);

            var grade = gradeMarks.FirstOrDefault(g => percentage >= g.PercentageFrom && percentage <= g.PercentageUpto);

            return grade?.GradeName ?? "No Grade";
        }

    }




}
