using SMSystem.Entity.ModelDTO.ClasstimetableDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models;
using System.Globalization;
using System.Xml;

namespace SMSystem.Services.Mappers
{
    public static class ClasstimetableMapper
    {
        public static GettimetableDTO ToGettimetableDTO(this ClassTimetable classtableDTO)
        {
            return new GettimetableDTO
            {
                classtimetableId = classtableDTO.classtimetableId,
                Day = classtableDTO.Day,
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
            schoolId=classtableDTO.schoolId,
            academicyearId=classtableDTO.academicyearId,
            };

        }

        public static ClassTimetable ToCreatetimetableDTO(this CreatetimetableDTO createtableDTO)
        {
            return new ClassTimetable
            {
                Day = createtableDTO.Day,
                TimeFrom = createtableDTO.TimeFrom,
                TimeTo = createtableDTO.TimeTo,
                classId = createtableDTO.classId,
                divisionId = createtableDTO.divisionId,
                subId = createtableDTO.subId,
                teacherId = createtableDTO.teacherId,
                schoolId=createtableDTO.schoolId,
                academicyearId=createtableDTO.academicyearId,
            };
        }
        public static IEnumerable<DayTimetableDTO> ToDayTimetableDTOs(IEnumerable<ClassTimetable> timetables)
        {
            var orderedDays = new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
            var grouptimetables = timetables.GroupBy(t => t.Day).Select(g => new DayTimetableDTO
            {
                Day = g.Key,
                Timetables = g.Select(t => new SubjecttimeDTO
                {
                    classtimetableId = t.classtimetableId,
                    subId = t.subId,
                    SubjectName = t.subject?.Name,
                    TimeFrom = ConvertTo12HourFormat(t.TimeFrom),
                    TimeTo = ConvertTo12HourFormat(t.TimeTo),
                    classId = t.classId,
                    ClassName = t.Class?.Name,
                    divisionId = t.divisionId,
                    DivisionName = t.division?.Name

                }).ToList()
            }).ToList();
            return grouptimetables
      .OrderBy(dto => Array.IndexOf(orderedDays, dto.Day))
      .ToList();

        }
        public static IEnumerable<DayClassDivisionTimetableDTO> ToDayClassDivisionTimetableDTOs(IEnumerable<ClassTimetable> timetables)
        {
            var orderedDays = new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

            var groupedtimetables = timetables
                .GroupBy(t => t.Day)
                .Select(dayGroup => new DayClassDivisionTimetableDTO
                {
                    Day = dayGroup.Key,
                    ClassDivisionTimetables = dayGroup.OrderBy(t => ConvertToTimeSpan(t.TimeFrom))
                        .GroupBy(t => new { ClassName = t.Class.Name, DivisionName = t.division.Name })
                        .Select(classDivGroup => new ClassDivisionTimetableDTO
                        {
                            ClassName = classDivGroup.Key.ClassName,
                            DivisionName = classDivGroup.Key.DivisionName,
                            Timetables = classDivGroup.Select(t => new classdivisionDTO
                            {
                                SubjectName = t.subject?.Name,
                                TimeFrom = ConvertTo12HourFormat(t.TimeFrom),
                                TimeTo = ConvertTo12HourFormat(t.TimeTo)
                            }).ToList()
                        }).ToList()
                }).ToList();
            return groupedtimetables
       .OrderBy(dto => Array.IndexOf(orderedDays, dto.Day))
       .ToList();
        }

        public static GetClassAndDivisionOfTeacherDto ToGetClassAndDivisionOfTeacher(this ClassTimetable CLModel)
        {
            return new GetClassAndDivisionOfTeacherDto
            {
                ClassId = CLModel.classId,
                ClassName = CLModel.Class != null ? CLModel.Class.Name : null,
                DivisionId = CLModel.divisionId,
                DivisionName = CLModel.division != null ? CLModel.division.Name : null,
            };
        }
     
        // Updated NormalizeTimeString function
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

            if (time.EndsWith("AM") || time.EndsWith("PM"))
            {
                if (!time.Contains(" "))
                {
                    time = time.Insert(time.Length - 2, " ");
                }
            }

            foreach (var format in formats)
            {
                if (DateTime.TryParseExact(time, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDateTime))
                {
                    return parsedDateTime.TimeOfDay;
                }
            }

            Console.WriteLine($"Failed to parse time string: '{time}'");
            throw new FormatException($"String '{time}' was not recognized as a valid TimeSpan.");
        }
    }
}
