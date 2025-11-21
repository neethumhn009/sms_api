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
    public static class studentclasstimetableMapper
    {
        public static studenttimetabledto ToTimetableDTO(ClassTimetable classTimetable)
        {
            return new studenttimetabledto
            {
                StudentId = classTimetable.Class.Students.First().StudentId,
                StudentName = classTimetable.Class.Students.First().FirstName,
                ClassName = classTimetable.Class.Name,
                TimeFrom = ConvertTo12HourFormat(classTimetable.TimeFrom),
                TimeTo = ConvertTo12HourFormat(classTimetable.TimeTo),
                SubjectName = classTimetable.subject.Name,
                TeacherName = classTimetable.teacher != null
    ? $"{classTimetable.teacher.FirstName} " +
      $"{(string.IsNullOrWhiteSpace(classTimetable.teacher.MiddleName) ? "" : classTimetable.teacher.MiddleName + " ")}" +
      $"{classTimetable.teacher.LastName}"
    : null,
            };
        }

        public static List<DailyTimetableDTO> ToDailyTimetableDTO(List<ClassTimetable> classTimetables)
        {
            var orderedDays = new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
            var grouptimetables= classTimetables
         .GroupBy(ct => ct.Day) // Group timetables by day
         .Select(group => new DailyTimetableDTO
         {
             Day = group.Key,
             Timetables = group
                 .OrderBy(ct => ct.TimeFrom) // Sort timetables by TimeFrom in ascending order
                 .Select(ToTimetableDTO)
                 .ToList()
         })
         .ToList();
            return grouptimetables
    .OrderBy(dto => Array.IndexOf(orderedDays, dto.Day))
    .ToList();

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
