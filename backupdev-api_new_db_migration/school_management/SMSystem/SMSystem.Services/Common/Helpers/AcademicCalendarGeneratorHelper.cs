namespace SMSystem.Services.Common.Helpers;


public static class AcademicCalendarGeneratorHelper
{
    public class AcademicWeek
    {
        /// <summary>
        /// Index of the week starting from 1 for the academic period.
        /// </summary>
        public int WeekIndex { get; set; }
        public DateTime WeekStart { get; set; } // Monday of the week (may be before academic start)
        public DateTime WeekEnd { get; set; }   // Last included day for that week (<= Friday and <= academic end)
        public List<DateTime> Days { get; set; } = new();
        public bool ContainsLeapDay { get; set; }
    }

    public static List<AcademicWeek> GenerateAcademicWeeks(DateOnly academicStart, DateOnly academicEnd,
        int daysPerWeek = 5)
    {
        var datetimeStart = new DateTime(academicStart.Year, academicStart.Month, 1);
        var datetimeEnd = new DateTime(academicEnd.Year, academicEnd.Month, academicEnd.Day);
        return GenerateAcademicWeeks(datetimeStart, datetimeEnd, daysPerWeek);
    }

    // Generates academic weeks between academicStart and academicEnd (inclusive).
    // daysPerWeek must be between 1 and 5. Weeks start on Monday and include up to daysPerWeek days (Mon..Fri).
    public static List<AcademicWeek> GenerateAcademicWeeks(DateTime academicStart, DateTime academicEnd, int daysPerWeek = 5)
    {
        if (academicEnd < academicStart)
            throw new ArgumentException("academicEnd must be on or after academicStart");

        if (daysPerWeek < 1 || daysPerWeek > 5)
            throw new ArgumentOutOfRangeException(nameof(daysPerWeek), "daysPerWeek must be between 1 and 5");

        // Normalize to dates only
        academicStart = academicStart.Date;
        academicEnd = academicEnd.Date;

        // Find the Monday on or before the academicStart (so first week can include days starting at academicStart)
        DateTime firstMonday = GetMondayOnOrBefore(academicStart);

        var weeks = new List<AcademicWeek>();
        int weekIndex = 1;
        DateTime currentWeekStart = firstMonday;

        while (currentWeekStart <= academicEnd)
        {
            var days = new List<DateTime>();

            for (int i = 0; i < daysPerWeek; i++)
            {
                DateTime day = currentWeekStart.AddDays(i); // Mon + i
                if (day < academicStart) continue; // skip days before academicStart
                if (day > academicEnd) break;      // stop if beyond academicEnd

                // day will always be Mon..Fri because i < 5
                days.Add(day);
            }

            if (days.Count > 0)
            {
                var week = new AcademicWeek
                {
                    WeekIndex = weekIndex,
                    WeekStart = currentWeekStart,
                    WeekEnd = days.Last(),
                    Days = days,
                    ContainsLeapDay = days.Any(d => d.Month == 2 && d.Day == 29)
                };

                weeks.Add(week);
                weekIndex++;
            }

            currentWeekStart = currentWeekStart.AddDays(7); // move to next Monday
        }

        return weeks;
    }

    private static DateTime GetMondayOnOrBefore(DateTime date)
    {
        // DayOfWeek: Sunday = 0, Monday = 1, ..., Saturday = 6
        int diff = ((int)date.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
        return date.AddDays(-diff).Date;
    }
}