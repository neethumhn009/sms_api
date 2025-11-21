using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.TimeTableDTO;

/// <summary>
/// DTO for complete timetable setup configuration
/// </summary>
public class TimetableSetupDto
{
    public int SchoolId { get; set; }
    public int AcademicYearId { get; set; }
    public int AcademicStageId { get; set; }
    public GeneralSettingsDto? GeneralSettings { get; set; }
    public TimetableConfigDto? TimetableConfig { get; set; }
    public List<BreakSetupDto>? Breaks { get; set; }
    public ConstraintsDto? Constraints { get; set; }
    public ValidationRulesDto? ValidationRules { get; set; }
}

/// <summary>
/// General Settings for timetable
/// </summary>
public class GeneralSettingsDto
{
    public string? NumberOfWorkingDays { get; set; } // e.g., "Mon-Fri"
    public TimeSpan? SchoolStartTime { get; set; }
    public TimeSpan? SchoolEndTime { get; set; }
    public List<int>? ClassesThatMustNotOccurAtFirstPeriod { get; set; }
    public bool AvoidBackToBackHeavySubjects { get; set; }
    public bool ClassTeacherShouldTakeFirstPeriod { get; set; }
}

/// <summary>
/// Timetable Configuration
/// </summary>
public class TimetableConfigDto
{
    public int NumberOfPeriodsPerDay { get; set; }
    public int? DurationOfEachPeriod { get; set; } // in minutes (if uniform)
    public bool CustomDurationPerPeriod { get; set; }
    public List<PeriodDurationDto>? PeriodDurations { get; set; }
}

/// <summary>
/// Individual period duration configuration
/// </summary>
public class PeriodDurationDto
{
    public int PeriodNumber { get; set; }
    public int DurationInMinutes { get; set; }
}

/// <summary>
/// Break setup configuration
/// </summary>
public class BreakSetupDto
{
    public string? BreakName { get; set; }
    public int DurationInMinutes { get; set; }
    public string? Position { get; set; } // e.g., "After Period 1", "After Period 2"
}

/// <summary>
/// Constraints for timetable generation
/// </summary>
public class ConstraintsDto
{
    public int TeacherOccupancyThreshold { get; set; } // percentage
    public int MaximumContinuousPeriodsPerDayForTeacher { get; set; }
}

/// <summary>
/// Validation rules for timetable
/// </summary>
public class ValidationRulesDto
{
    public TeacherRulesDto? TeacherRules { get; set; }
    public ClassRulesDto? ClassRules { get; set; }
}

/// <summary>
/// Teacher validation rules
/// </summary>
public class TeacherRulesDto
{
    public bool NoDoubleBookingForTeachers { get; set; }
    public bool RespectTeacherAvailability { get; set; }
    public bool ContractHoursNotExceeded { get; set; }
    public bool BalancedTeacherLoad { get; set; }
}

/// <summary>
/// Class validation rules
/// </summary>
public class ClassRulesDto
{
    public bool NoSubjectOverlapInClass { get; set; }
    public bool WeeklyPeriodsMet { get; set; }
    public bool FirstPeriodByClassTeacher { get; set; }
}

