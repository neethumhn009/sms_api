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
    public static class TimetableMapper
    {
        public static Getclasstimetabledto ToGetclasstimetabledto(this ClassTimetable classtableDTO)
        {
            return new Getclasstimetabledto
            {
                classtimetableId = classtableDTO.classtimetableId,

                TimeFrom = ConvertTo12HourFormat(classtableDTO.TimeFrom),
                TimeTo = ConvertTo12HourFormat(classtableDTO.TimeTo),
                classId = classtableDTO.classId,
                ClassName = classtableDTO.Class != null ? classtableDTO.Class.Name : null,
                divisionId = classtableDTO.divisionId,
                DivisionName = classtableDTO.division != null ? classtableDTO.division.Name : null,
                subId = classtableDTO.subId,
                SubjectName = classtableDTO.subject != null ? classtableDTO.subject.Name : null,
                teacherId = classtableDTO.teacherId,
                TeacherName = classtableDTO.teacher != null
    ? $"{classtableDTO.teacher.FirstName} " +
      $"{(string.IsNullOrWhiteSpace(classtableDTO.teacher.MiddleName) ? "" : classtableDTO.teacher.MiddleName + " ")}" +
      $"{classtableDTO.teacher.LastName}"
    : null,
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


        public static List<GroupedTimetableDTO> ToGroupedTimetableDTOs(IEnumerable<ClassTimetable> timetables)
        {
            var groupedTimetables=timetables
        .GroupBy(t => t.Day) // Group timetables by day
        .Select(g => new GroupedTimetableDTO
        {
            Day = g.Key,
            Timetables = g
                .OrderBy(t => ConvertToTimeSpan(t.TimeFrom))  // Sort timetables by TimeFrom in ascending order
                .Select(t => t.ToGetclasstimetabledto()) // Convert each timetable to DTO
                .ToList()
        })
        .ToList();
            var orderedDays = new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
            return groupedTimetables
                .OrderBy(dto => Array.IndexOf(orderedDays, dto.Day))
                .ToList();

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
