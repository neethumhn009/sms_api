using System;
using SMSystem.Entity.ModelDTO.WeeklyPlannerDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces;

public interface IWeeklyPlanner
{
    Task<WeeklyPlanner> CreateWeeklyPlanAsync(int schoolId, string teacherId, CreateWeeklyPlanDto dtoModel);
    Task<List<GetWeeklyPlanDto>> GetWeeklyPlanAsync(string teacherId);
    Task<GetWeeklyPlanDto> GetWeeklyPlanDetailAsync(string teacherId, int weeklyPlanId);
    Task<WeeklyPlanner> UpdateWeeklyPlanAsync(string teacherId, int weeklyPlanId, UpdateWeeklyPlanDto dtoModel);
    Task<string?> DeleteWeeklyPlanAsync(string teacherId, int weeklyPlanId);
    Task<object> FilterWeeklyPlanAsync(string teacherId, DateOnly Date, TimeOnly StartTime, TimeOnly EndTime, int ClassId, int divisionId, int subjectId);

}
