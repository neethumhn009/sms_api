using System;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.WeeklyPlannerDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository;

public class WeeklyPlannerRepository : IWeeklyPlanner
{

    private readonly ApplicationDbContext _context;
    public WeeklyPlannerRepository(ApplicationDbContext context)
    {
        _context = context;

    }

    public async Task<WeeklyPlanner> CreateWeeklyPlanAsync(int schoolId, string teacherId, CreateWeeklyPlanDto dtoModel)
    {
        var teacher = await _context.Teacher
            .FirstOrDefaultAsync(t => t.Id == teacherId && t.SchoolId == schoolId)
            ?? throw new Exception("Teacher details not found");

        var subject = await _context.Subject
            .FirstOrDefaultAsync(s => s.SubjectId == dtoModel.SubjectId && s.SchoolId == schoolId)
            ?? throw new Exception("Subject details not found");

        var classDetails = await _context.Classes
            .FirstOrDefaultAsync(c => c.ClassId == dtoModel.ClassId && c.SchoolId == schoolId)
            ?? throw new Exception("Class details not found");

        var division = await _context.Divisions
            .FirstOrDefaultAsync(d => d.DivisionId == dtoModel.DivisionId && d.ClassId == classDetails.ClassId)
            ?? throw new Exception("Division details not found");

        // Validate teacher-class and teacher-subject mappings
        bool hasAccessToClass = await _context.TeacherClasses
            .AnyAsync(tc => tc.TeacherId == teacherId && tc.ClassId == classDetails.ClassId);
        
        bool hasAccessAsClassTeacher = await _context.Assignteachers.AnyAsync(t => t.teacher_id == teacherId && t.class_id == classDetails.ClassId);

        if (!hasAccessToClass && !hasAccessAsClassTeacher)
            throw new Exception("Teacher does not have access to this class.");

        bool teachesSubject = await _context.TeacherSubjects
            .AnyAsync(ts => ts.TeacherId == teacherId && ts.subjectId == subject.SubjectId);

        if (!teachesSubject)
            throw new Exception("Teacher is not assigned to this subject.");

        bool classTeachesSubject = await _context.ClassAndSubjects
            .AnyAsync(cs => cs.ClassId == classDetails.ClassId && cs.SubjectId == subject.SubjectId);

        if (!classTeachesSubject)
            throw new Exception("This class is not assigned to the selected subject.");

        var existingPlan = await _context.WeeklyPlanners.FirstOrDefaultAsync(wp =>
        wp.Date == dtoModel.Date && wp.StartTime == dtoModel.StartTime && wp.EndTime == dtoModel.EndTime && wp.ClassId == dtoModel.ClassId && wp.DivisionId == dtoModel.DivisionId);

        if (existingPlan is not null) throw new Exception("A topic is already scheduled for this time in the class. Please update the existing record if you need to make changes.");


        // Create new weekly plan
        var newPlan = new WeeklyPlanner
        {
            Date = dtoModel.Date,
            StartTime = dtoModel.StartTime,
            EndTime = dtoModel.EndTime,
            Topic = dtoModel.Topic,
            SubjectId = dtoModel.SubjectId,
            ClassId = dtoModel.ClassId,
            DivisionId = dtoModel.DivisionId,
            TeacherId = teacherId
        };

        await _context.WeeklyPlanners.AddAsync(newPlan);
        await _context.SaveChangesAsync();

        return newPlan;
    }


    public async Task<string?> DeleteWeeklyPlanAsync(string teacherId, int weeklyPlanId)
    {
        var existingPlan = await _context.WeeklyPlanners
        .FirstOrDefaultAsync(wp => wp.Id == weeklyPlanId && wp.TeacherId == teacherId);
        if (existingPlan is null) throw new Exception("plan details not found.");

        _context.WeeklyPlanners.Remove(existingPlan);
        await _context.SaveChangesAsync();

        return "Data deleted successfully";

    }

    // Filter
    public Task<object> FilterWeeklyPlanAsync(string teacherId, DateOnly Date, TimeOnly StartTime, TimeOnly EndTime, int ClassId, int divisionId, int subjectId)
    {
        throw new NotImplementedException();
    }

    public async Task<List<GetWeeklyPlanDto>> GetWeeklyPlanAsync(string teacherId)
    {
        var teacher = await _context.Teacher.FindAsync(teacherId);
        if (teacher is null) throw new Exception("Teacher details not found");

        var weeklyPlans = await _context.WeeklyPlanners
            .Where(wp => wp.TeacherId == teacherId)
            .Select(wp => new GetWeeklyPlanDto(
                wp.Id,
                wp.Topic,
                wp.Date,
                wp.StartTime,
                wp.EndTime,
                wp.SubjectId,
                wp.Subject!.Name,
                wp.ClassId,
                wp.Class!.Name,
                wp.DivisionId,
                wp.Division.Name
            ))
            .ToListAsync();

        return weeklyPlans;
    }

    public async Task<GetWeeklyPlanDto> GetWeeklyPlanDetailAsync(string teacherId, int weeklyPlanId)
    {
        var teacher = await _context.Teacher.FindAsync(teacherId);
        if (teacher is null) throw new Exception("Teacher details not found");

        var weeklyPlans = await _context.WeeklyPlanners
        .Include(wp => wp.Subject)
        .Include(wp => wp.Class)
        .Include(wp => wp.Division)
        .FirstOrDefaultAsync(wp => wp.TeacherId == teacherId && wp.Id == weeklyPlanId);

        if (weeklyPlans is null) throw new Exception("plan details not found");

        var response = new GetWeeklyPlanDto(
                weeklyPlans.Id,
                weeklyPlans.Topic,
                weeklyPlans.Date,
                weeklyPlans.StartTime,
                weeklyPlans.EndTime,
                weeklyPlans.SubjectId,
                weeklyPlans.Subject!.Name,
                weeklyPlans.ClassId,
                weeklyPlans.Class!.Name,
                weeklyPlans.DivisionId,
                weeklyPlans.Division.Name
            );

        return response;
    }

    public async Task<WeeklyPlanner> UpdateWeeklyPlanAsync(string teacherId, int weeklyPlanId, UpdateWeeklyPlanDto dtoModel)
    {
        var existingPlan = await _context.WeeklyPlanners
            .FirstOrDefaultAsync(wp => wp.Id == weeklyPlanId && wp.TeacherId == teacherId)
            ?? throw new Exception("Plan details not found.");

        // Validate related entities in one query
        var relatedEntities = await (
            from t in _context.Teacher.Where(t => t.Id == teacherId)
            from s in _context.Subject.Where(s => s.SubjectId == dtoModel.SubjectId)
            from c in _context.Classes.Where(c => c.ClassId == dtoModel.ClassId)
            from d in _context.Divisions.Where(d => d.DivisionId == dtoModel.DivisionId && d.ClassId == dtoModel.ClassId)
            select new { Teacher = t, Subject = s, Class = c, Division = d }
        ).FirstOrDefaultAsync();

        if (relatedEntities is null) throw new Exception("One or more related details not found.");

        // Validate mappings
        bool hasAccessToClass = await _context.TeacherClasses
            .AnyAsync(tc => tc.TeacherId == teacherId && tc.ClassId == dtoModel.ClassId);

        bool teachesSubject = await _context.TeacherSubjects
            .AnyAsync(ts => ts.TeacherId == teacherId && ts.subjectId == dtoModel.SubjectId);

        bool classTeachesSubject = await _context.ClassAndSubjects
            .AnyAsync(cs => cs.ClassId == dtoModel.ClassId && cs.SubjectId == dtoModel.SubjectId);

        bool hasAccessAsClassTeacher = await _context.Assignteachers.AnyAsync(t => t.teacher_id == teacherId && t.class_id == dtoModel.ClassId);

        if (!hasAccessToClass &&! hasAccessAsClassTeacher)
            throw new Exception("Teacher does not have access to this class.");

        if (!teachesSubject)
            throw new Exception("Teacher is not assigned to this subject.");

        if (!classTeachesSubject)
            throw new Exception("This class is not assigned to the selected subject.");

        // Update only modified fields instead of creating a new object
        existingPlan.Date = dtoModel.Date;
        existingPlan.StartTime = dtoModel.StartTime;
        existingPlan.EndTime = dtoModel.EndTime;
        existingPlan.Topic = dtoModel.Topic;
        existingPlan.SubjectId = dtoModel.SubjectId;
        existingPlan.ClassId = dtoModel.ClassId;
        existingPlan.DivisionId = dtoModel.DivisionId;

        await _context.SaveChangesAsync();

        return existingPlan;
    }

}
