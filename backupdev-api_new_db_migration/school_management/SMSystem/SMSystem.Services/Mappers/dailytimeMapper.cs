using SMSystem.Entity.ModelDTO.ClasstimetableDTO;
using SMSystem.Entity.Models; 
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class dailytimeMapper
    {
        public static TimetableResponseDTO ToTimetableResponseDTO(IEnumerable<ClassTimetable> timetables)
        {
            var firstTimetable = timetables.FirstOrDefault();

            if (firstTimetable == null)
            {
                // Handle the case when the timetables collection is empty
                return null; // Or throw an exception based on your needs
            }

            var orderedDays = new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

            var groupedAndOrderedTimetables = timetables
                .GroupBy(t => t.Day)
                .Select(g => new Dailytimedto
                {
                    Day = g.Key,
                    Timetables = g
                        .OrderBy(t => ConvertToTimeSpan(t.TimeFrom)) // Ensure sorting by time here
                        .Select(t => new SubjectsTimeDTO
                        {
                            classtimetableId = t.classtimetableId,
                            subId = t.subId,
                            SubjectName = t.subject?.Name,
                            TimeFrom = ConvertTo12HourFormat(t.TimeFrom),
                            TimeTo = ConvertTo12HourFormat(t.TimeTo),
                            teacherId = t.teacherId,
                            TeacherName = t.teacher != null
    ? $"{t.teacher.FirstName} " +
      $"{(string.IsNullOrWhiteSpace(t.teacher.MiddleName) ? "" : t.teacher.MiddleName + " ")}" +
      $"{t.teacher.LastName}"
    : null,
                        }).ToList()
                })
                .OrderBy(dto => Array.IndexOf(orderedDays, dto.Day)) // Order days based on predefined order
                .ToList();

            return new TimetableResponseDTO
            {
                classId = firstTimetable.classId,
                ClassName = firstTimetable.Class?.Name,
                divisionId = firstTimetable.divisionId,
                DivisionName = firstTimetable.division?.Name,
                AcademicYear = $"{firstTimetable.AcademicYear.StartDate.Year}-{firstTimetable.AcademicYear.EndDate.Year}", // Example format
                SchoolName = firstTimetable.AcademicYear.School.SchoolName,
                DayTimetables = groupedAndOrderedTimetables
            };

        
        }
        private static string NormalizeTimeString(string time)
        {
            // Ensure the time string has a space before AM/PM
            if (time.Contains("AM") || time.Contains("PM"))
            {
                if (!time.Contains(" "))
                {
                    time = time.Insert(time.Length - 2, " ");
                }
            }

            return time;
        }

        private static string ConvertTo12HourFormat(string time)
        {
            time = NormalizeTimeString(time);
            var formats = new[]
            {
        "HH:mm:ss",        // 24-hour format with seconds
        "HH:mm",           // 24-hour format without seconds
        "hh:mm:ss tt",     // 12-hour format with seconds
        "hh:mm tt"         // 12-hour format without seconds
    };

            if (DateTime.TryParseExact(time, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDateTime))
            {
                return parsedDateTime.ToString("hh:mm:ss tt");
            }

            // Log or handle the error
            Console.WriteLine($"Failed to convert time string: '{time}'");
            throw new FormatException($"String '{time}' was not recognized as a valid time.");
        }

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
    }
}

