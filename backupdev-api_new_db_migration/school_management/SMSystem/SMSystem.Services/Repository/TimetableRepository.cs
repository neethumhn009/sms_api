using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.Common;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.TimeTableDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System.Text.Json;
using SMSystem.Services.Common.Helpers;
using SMSystem.Services.Common.Types;

namespace SMSystem.Services.Repository;

public class TimetableRepository : ITimetableRepostory
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<TimetableRepository> _logger;

    public TimetableRepository(ApplicationDbContext context, ILogger<TimetableRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public Task<ApiResult<string>> TimetableInputs(int schoolId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task<ApiResult<TimetableSetupResponseDto>> CreateTimetableSetup(
        TimetableSetupDto setupDto,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Creating timetable setup for SchoolId: {SchoolId}, AcademicYearId: {AcademicYearId}",
                setupDto.SchoolId, setupDto.AcademicYearId);

            // Check if setup already exists for this school and academic year
            var existingSetup = await _context.TimetableConfigs
                .FirstOrDefaultAsync(tc =>
                    tc.SchoolId == setupDto.SchoolId &&
                    tc.AcademicStageId == setupDto.AcademicStageId &&
                    tc.AcademicYearId == setupDto.AcademicYearId,
                    cancellationToken);

            if (existingSetup != null)
            {
                _logger.LogWarning("Timetable setup already exists for SchoolId: {SchoolId}, AcademicYearId: {AcademicYearId}",
                    setupDto.SchoolId, setupDto.AcademicYearId);
                return new ApiResult<TimetableSetupResponseDto>
                {
                    Success = false,
                    Message = "Timetable setup already exists for this academic year"
                };
            }

            // Store the entire setup as JSON in TimetableConfig
            var config = new TimetableConfig
            {
                SchoolId = setupDto.SchoolId,
                AcademicStageId = setupDto.AcademicStageId,
                AcademicYearId = setupDto.AcademicYearId,
                DataValue = JsonSerializer.Serialize(setupDto)
            };

            _context.TimetableConfigs.Add(config);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Timetable setup created successfully with Id: {Id} for SchoolId: {SchoolId}, AcademicYearId: {AcademicYearId}",
                config.Id, setupDto.SchoolId, setupDto.AcademicYearId);

            var response = new TimetableSetupResponseDto
            {
                Id = config.Id,
                SchoolId = setupDto.SchoolId,
                AcademicYearId = setupDto.AcademicYearId,
                AcademicStageId = setupDto.AcademicStageId,
                GeneralSettings = setupDto.GeneralSettings,
                TimetableConfig = setupDto.TimetableConfig,
                Breaks = setupDto.Breaks,
                Constraints = setupDto.Constraints,
                ValidationRules = setupDto.ValidationRules,
                CreatedAt = DateTime.UtcNow
            };

            return new ApiResult<TimetableSetupResponseDto>
            {
                Success = true,
                Data = response,
                Message = "Timetable setup created successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating timetable setup for SchoolId: {SchoolId}, AcademicYearId: {AcademicYearId}",
                setupDto.SchoolId, setupDto.AcademicYearId);
            return new ApiResult<TimetableSetupResponseDto>
            {
                Success = false,
                Message = $"Error creating timetable setup: {ex.Message}"
            };
        }
    }

    public async Task<ApiResult<TimetableSetupResponseDto>> UpdateTimetableSetup(
        int setupId,
        TimetableSetupDto setupDto,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Updating timetable setup with Id: {SetupId}", setupId);

            var config = await _context.TimetableConfigs
                .FirstOrDefaultAsync(tc => tc.Id == setupId, cancellationToken);

            if (config == null)
            {
                _logger.LogWarning("Timetable setup not found with Id: {SetupId}", setupId);
                return new ApiResult<TimetableSetupResponseDto>
                {
                    Success = false,
                    Message = "Timetable setup not found"
                };
            }

            config.DataValue = JsonSerializer.Serialize(setupDto);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Timetable setup updated successfully with Id: {SetupId}", setupId);

            var response = new TimetableSetupResponseDto
            {
                Id = config.Id,
                SchoolId = setupDto.SchoolId,
                AcademicYearId = setupDto.AcademicYearId,
                AcademicStageId = setupDto.AcademicStageId,
                GeneralSettings = setupDto.GeneralSettings,
                TimetableConfig = setupDto.TimetableConfig,
                Breaks = setupDto.Breaks,
                Constraints = setupDto.Constraints,
                ValidationRules = setupDto.ValidationRules,
                UpdatedAt = DateTime.UtcNow
            };

            return new ApiResult<TimetableSetupResponseDto>
            {
                Success = true,
                Data = response,
                Message = "Timetable setup updated successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating timetable setup with Id: {SetupId}", setupId);
            return new ApiResult<TimetableSetupResponseDto>
            {
                Success = false,
                Message = $"Error updating timetable setup: {ex.Message}"
            };
        }
    }

    public async Task<Result<TimetableSetupResponseDto>> GetTimetableSetup(
        int schoolId,
        int academicYearId,
        int academicStageId,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Retrieving timetable setup for SchoolId: {SchoolId}, AcademicYearId: {AcademicYearId}",
                schoolId, academicYearId);

            var config = await _context.TimetableConfigs
                .FirstOrDefaultAsync(tc =>
                    tc.SchoolId == schoolId &&
                    tc.AcademicYearId == academicYearId &&
                    tc.AcademicStageId == academicStageId,
                    cancellationToken);

            if (config == null)
            {
                _logger.LogWarning("Timetable setup not found for SchoolId: {SchoolId}, AcademicYearId: {AcademicYearId}",
                    schoolId, academicYearId);
                return Result<TimetableSetupResponseDto>.FromNotFoundError("The timetable configuration was not found.");
            }

            var setupDto = JsonSerializer.Deserialize<TimetableSetupDto>(config.DataValue!);

            if (setupDto == null)
            {
                _logger.LogError("Failed to deserialize timetable setup data for SchoolId: {SchoolId}, AcademicYearId: {AcademicYearId}",
                    schoolId, academicYearId);
                return Result<TimetableSetupResponseDto>.FromValidationError(["The timetable configuration data is invalid."]);
            }

            _logger.LogInformation("Timetable setup retrieved successfully for SchoolId: {SchoolId}, AcademicYearId: {AcademicYearId}",
                schoolId, academicYearId);

            var response = new TimetableSetupResponseDto
            {
                Id = config.Id,
                SchoolId = setupDto.SchoolId,
                AcademicYearId = setupDto.AcademicYearId,
                AcademicStageId = setupDto.AcademicStageId,
                GeneralSettings = setupDto.GeneralSettings,
                TimetableConfig = setupDto.TimetableConfig,
                Breaks = setupDto.Breaks,
                Constraints = setupDto.Constraints,
                ValidationRules = setupDto.ValidationRules,
                CreatedAt = DateTime.UtcNow
            };

            return Result<TimetableSetupResponseDto>.FromSuccess(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving timetable setup for SchoolId: {SchoolId}, AcademicYearId: {AcademicYearId}",
                schoolId, academicYearId);
            return Result<TimetableSetupResponseDto>.FromInternalServerError("Error retrieving timetable setup.");
        }
    }

    public async Task<ApiResult<bool>> DeleteTimetableSetup(int setupId, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Deleting timetable setup with Id: {SetupId}", setupId);

            var config = await _context.TimetableConfigs
                .FirstOrDefaultAsync(tc => tc.Id == setupId, cancellationToken);

            if (config == null)
            {
                _logger.LogWarning("Timetable setup not found with Id: {SetupId} for deletion", setupId);
                return new ApiResult<bool>
                {
                    Success = false,
                    Message = "Timetable setup not found"
                };
            }

            _context.TimetableConfigs.Remove(config);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Timetable setup deleted successfully with Id: {SetupId}", setupId);

            return new ApiResult<bool>
            {
                Success = true,
                Data = true,
                Message = "Timetable setup deleted successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting timetable setup with Id: {SetupId}", setupId);
            return new ApiResult<bool>
            {
                Success = false,
                Message = $"Error deleting timetable setup: {ex.Message}"
            };
        }
    }

    public async Task<Result<int>> CreateTimetable(TimeTableCreateDto dto, CancellationToken cancellationToken)
    {
        try
        {
            #region Validation logic
            // Check if the setup exists.
            var timetableConfiguration = await _context.TimetableConfigs
                .FirstOrDefaultAsync(tc => tc.Id == dto.ConfigurationId, cancellationToken);

            if (timetableConfiguration == null)
                return Result<int>.FromValidationError(["Timetable setup not found"]);

            // Check if the class exists
            var @class = await _context.Classes
                .FirstOrDefaultAsync(c => c.ClassId == dto.ClassId, cancellationToken);

            if (@class == null)
                return Result<int>.FromValidationError(["Class not found"]);

            // Check if the division exists.
            var division = await _context.Divisions
                .FirstOrDefaultAsync(d => d.DivisionId == dto.DivisionId, cancellationToken);

            if (division == null)
                return Result<int>.FromValidationError(["Division not found"]);

            // Check if the academic year exists.
            var academicYear = await _context.AcademicYear
                .FirstOrDefaultAsync(a => a.AcademicYearId == dto.AcademicYearId, cancellationToken);

            if (academicYear == null)
                return Result<int>.FromValidationError(["Academic year not found"]);

            // Check if the setup exists.
            var configuration = await _context.TimetableConfigs
                .FirstOrDefaultAsync(tc => tc.Id == dto.ConfigurationId, cancellationToken);

            if (configuration == null)
                return Result<int>.FromValidationError(["Timetable setup not found"]);

            // Deserialize the timetable setup data.
            var timetableSettings = JsonSerializer.Deserialize<TimetableSetupDto>(configuration.DataValue);
            if (timetableSettings == null)
                return Result<int>.FromValidationError(["Invalid timetable setup data"]);

            if(timetableSettings.GeneralSettings == null)
                return Result<int>.FromValidationError(["General settings are missing in timetable setup"]);

            if(timetableSettings.TimetableConfig == null)
                return Result<int>.FromValidationError(["Timetable configuration is missing in timetable setup"]);

            // Check if the timetable was already generated for the class/division/academic year.
            var existingTimetable = await _context.TimeTables
                .Include(t => t.TimetableMasters)
                .FirstOrDefaultAsync(t => t.AcademicYearId == dto.AcademicYearId &&
                                          t.AcademicStageId == timetableSettings.AcademicStageId, cancellationToken);

            if (existingTimetable != null)
            {
                if(existingTimetable.TimetableMasters.Any(m=>m.ClassId == dto.ClassId && m.DivisionId == dto.DivisionId))
                    return Result<int>.FromValidationError(["Timetable already exists for the selected academic year and stage"]);
            }

            // Validate Academic Stage.
            var academicStage = await _context.AcademicsStage
                .FirstOrDefaultAsync(a=>a.Id == timetableSettings.AcademicStageId, cancellationToken);

            if(academicStage == null)
                return Result<int>.FromValidationError(["Academic stage not found"]);

            #endregion

            var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            int schoolId = academicYear.SchoolId;
            var dt = DateTime.UtcNow;
            string versionName = $"v-{dt.ToString("yyyy-MM-dd HH:mm:ss")} | {academicStage.levelName}";

            // Create the timetable instance.
            Timetable timetable = existingTimetable ?? new Timetable()
            {
                AcademicYearId = dto.AcademicYearId,
                SchoolId = schoolId,
                // ClassId = dto.ClassId,
                // DivisionId = dto.DivisionId,
                TimeTableType = TimeTableTypes.Manual,
                CreatedDate = DateTime.UtcNow,
                LastModifiedDate = DateTime.UtcNow,
                Version = versionName,
                AcademicStageId = timetableSettings.AcademicStageId,
                Configuration = timetableConfiguration.DataValue
            };

            if (existingTimetable == null)
            {
                await _context.TimeTables.AddAsync(timetable, cancellationToken);
            }
            await _context.SaveChangesAsync(cancellationToken);

            // Generate the timetable slots.
            var startTime = timetableSettings.GeneralSettings.SchoolStartTime;
            var endTime = timetableSettings.GeneralSettings.SchoolEndTime;
            var academicStartDate = academicYear.StartDate;
            var academicEndDate = academicYear.EndDate;
            var numberOfClassesPerWeek = Convert.ToInt32(timetableSettings.GeneralSettings.NumberOfWorkingDays);
            var durationPerPeriodInMinutes = timetableSettings.TimetableConfig.DurationOfEachPeriod ?? 30;
            var numberOfPeriodsPerDay = timetableSettings.TimetableConfig.NumberOfPeriodsPerDay;

            // Group the slots based on the days of the week.
            var slotsByDayFromDto = dto.Slots
                .GroupBy(s => s.DayOfWeek);

            var yearCalendar =
                AcademicCalendarGeneratorHelper.GenerateAcademicWeeks(academicStartDate, academicEndDate,
                    numberOfClassesPerWeek);

            var masterData = new List<TimetableMaster>();

            foreach (var week in yearCalendar)
            {
                var dayOfWeekNUmber = 1;
                foreach (var day in week.Days)
                {
                    var dayOfWeek = (DaysOfWeek)dayOfWeekNUmber;
                    var masterEntry = new TimetableMaster()
                    {
                        ClassId = dto.ClassId,
                        DivisionId = dto.DivisionId,
                        DayOfWeek = (int)dayOfWeek,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        WeekOfYear = week.WeekIndex,
                        Period1SubjectId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 1)?
                            .SubjectId,
                        Period1TeacherId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 1)?
                            .TeacherId,
                        Period2SubjectId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 2)?
                            .SubjectId,
                        Period2TeacherId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 2)?
                            .TeacherId,
                        Period3SubjectId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 3)?
                            .SubjectId,
                        Period3TeacherId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 3)?
                            .TeacherId,
                        Period4SubjectId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 4)?
                            .SubjectId,
                        Period4TeacherId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 4)?
                            .TeacherId,
                        Period5SubjectId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 5)?
                            .SubjectId,
                        Period5TeacherId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 5)?
                            .TeacherId,
                        Period6TeacherId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 6)?
                            .TeacherId,
                        Period6SubjectId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 6)?
                            .SubjectId,
                        Period7SubjectId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 7)?
                            .SubjectId,
                        Period7TeacherId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 7)?
                            .TeacherId,
                        Period8SubjectId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 8)?
                            .SubjectId,
                        Period8TeacherId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 8)?
                            .TeacherId,
                        Period9SubjectId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 9)?
                            .SubjectId,
                        Period9TeacherId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 9)?
                            .TeacherId,
                        Period10SubjectId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 10)?
                            .SubjectId,
                        Period10TeacherId = dto.Slots.FirstOrDefault(s => s.DayOfWeek == dayOfWeek && s.PeriodNumber == 10)?
                            .TeacherId,
                        TimetableId = timetable.Id,
                        Date = DateOnly.FromDateTime(day)
                    };

                    masterData.Add(masterEntry);
                    dayOfWeekNUmber++;
                }
            }

            await _context.TimetableMasters.AddRangeAsync(masterData, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result<int>.FromSuccess(timetable.Id);
        }
        catch (Exception ex)
        {
            return Result<int>.FromInternalServerError("An error occurred while creating the timetable.");
        }
    }

    public async Task<Result<bool>> UpdateTimetable(int timetableId, TimetableUpdateDto dto,
        CancellationToken cancellationToken)
    {
        var masterIds = dto.TimetableMasters.Select(t => t.Id).ToList();
        var mastersFromDb = await _context.TimetableMasters
            .Where(t => masterIds.Contains(t.Id))
            .ToListAsync(cancellationToken);

        foreach (var master in dto.TimetableMasters)
        {
            var masterFromDb = mastersFromDb.FirstOrDefault(t => t.Id == master.Id);
            if (masterFromDb == null)
            {
                continue;
            }

            masterFromDb.Period1SubjectId = master.Period1SubjectId;
            masterFromDb.Period1TeacherId = master.Period1TeacherId;
            masterFromDb.Period2SubjectId = master.Period2SubjectId;
            masterFromDb.Period2TeacherId = master.Period2TeacherId;
            masterFromDb.Period3SubjectId = master.Period3SubjectId;
            masterFromDb.Period3TeacherId = master.Period3TeacherId;
            masterFromDb.Period4SubjectId = master.Period4SubjectId;
            masterFromDb.Period4TeacherId = master.Period4TeacherId;
            masterFromDb.Period5SubjectId = master.Period5SubjectId;
            masterFromDb.Period5TeacherId = master.Period5TeacherId;
            masterFromDb.Period6SubjectId = master.Period6SubjectId;
            masterFromDb.Period6TeacherId = master.Period6TeacherId;
            masterFromDb.Period7SubjectId = master.Period7SubjectId;
            masterFromDb.Period7TeacherId = master.Period7TeacherId;
            masterFromDb.Period8SubjectId = master.Period8SubjectId;
            masterFromDb.Period8TeacherId = master.Period8TeacherId;
            masterFromDb.Period9SubjectId = master.Period9SubjectId;
            masterFromDb.Period9TeacherId = master.Period9TeacherId;
            masterFromDb.Period10SubjectId = master.Period10SubjectId;
            masterFromDb.Period10TeacherId = master.Period10TeacherId;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<bool>.FromSuccess(true);
    }

    public async Task<Result<TimetableViewDto[]>> GetAll(int schoolId, CancellationToken cancellationToken)
    {
        var timetables = await _context.TimeTables
            .Include(t => t.AcademicYear)
            .Include(t => t.AcademicStage)
            .Include(t=>t.TimetableMasters)
            .Include(t => t.TimetableMasters)
            .ThenInclude(t => t.Class)
            .Include(t => t.TimetableMasters)
            .ThenInclude(t => t.Division)
            .Where(t=>t.SchoolId == schoolId)
            .Select(t=>new TimetableViewDto()
            {
                Id = t.Id,
                AcademicYearId = t.AcademicYearId,
                AcademicYearName = t.AcademicYear.Description,
                AcademicStageId = t.AcademicStageId,
                AcademicStage = t.AcademicStage.levelName,
                Status = t.Status,
                TimeTableType = t.TimeTableType,
                Version = t.Version,
                TimetableMasters = t.TimetableMasters.Select(m=>new TimetableMasterViewDto()
                {
                    Id = m.Id,
                    ClassId = m.ClassId,
                    ClassName = m.Class.Name,
                    DivisionId = m.DivisionId,
                    DivisionName = m.Division.Name,
                    DayOfWeek = m.DayOfWeek,
                    WeekOfYear = m.WeekOfYear,
                    Period1SubjectId = m.Period1SubjectId,
                    Period1TeacherId = m.Period1TeacherId,
                    Period2SubjectId = m.Period2SubjectId,
                    Period2TeacherId = m.Period2TeacherId,
                    Period3SubjectId = m.Period3SubjectId,
                    Period3TeacherId = m.Period3TeacherId,
                    Period4SubjectId = m.Period4SubjectId,
                    Period4TeacherId = m.Period4TeacherId,
                    Period5SubjectId = m.Period5SubjectId,
                    Period5TeacherId = m.Period5TeacherId,
                    Period6SubjectId = m.Period6SubjectId,
                    Period6TeacherId = m.Period6TeacherId,
                    Period7SubjectId = m.Period7SubjectId,
                    Period7TeacherId = m.Period7TeacherId,
                    Period8SubjectId = m.Period8SubjectId,
                    Period8TeacherId = m.Period8TeacherId,
                    Period9SubjectId = m.Period9SubjectId,
                    Period9TeacherId = m.Period9TeacherId,
                    Period10SubjectId = m.Period10SubjectId,
                    Period10TeacherId = m.Period10TeacherId,
                    Date = m.Date,
                }).ToList()
            })
            .ToListAsync(cancellationToken);

        return Result<TimetableViewDto[]>.FromSuccess(timetables.ToArray());
    }

    public async Task<Result<TimetableViewDto?>> GetById(int timetableId, CancellationToken cancellationToken)
    {
        var timetableFromDb = await _context.TimeTables
            .Include(t => t.AcademicYear)
            .Include(t => t.AcademicStage)
            .Include(t=>t.TimetableMasters)
            .Include(t => t.TimetableMasters)
            .ThenInclude(t => t.Class)
            .Include(t => t.TimetableMasters)
            .ThenInclude(t => t.Division)
            .Where(t=>t.Id == timetableId)
            .ToListAsync(cancellationToken);

            var timetable = timetableFromDb.Select(t=>new TimetableViewDto()
            {
                Id = t.Id,
                AcademicYearId = t.AcademicYearId,
                AcademicYearName = t.AcademicYear.Description,
                AcademicStageId = t.AcademicStageId,
                AcademicStage = t.AcademicStage.levelName,
                Status = t.Status,
                TimeTableType = t.TimeTableType,
                Version = t.Version,
                Configuration = JsonSerializer.Deserialize<TimetableSetupDto>(t.Configuration),
                TimetableMasters = t.TimetableMasters.Select(m=>new TimetableMasterViewDto()
                {
                    Id = m.Id,
                    ClassId = m.ClassId,
                    ClassName = m.Class.Name,
                    DivisionId = m.DivisionId,
                    DivisionName = m.Division.Name,
                    DayOfWeek = m.DayOfWeek,
                    WeekOfYear = m.WeekOfYear,
                    Period1SubjectId = m.Period1SubjectId,
                    Period1TeacherId = m.Period1TeacherId,
                    Period2SubjectId = m.Period2SubjectId,
                    Period2TeacherId = m.Period2TeacherId,
                    Period3SubjectId = m.Period3SubjectId,
                    Period3TeacherId = m.Period3TeacherId,
                    Period4SubjectId = m.Period4SubjectId,
                    Period4TeacherId = m.Period4TeacherId,
                    Period5SubjectId = m.Period5SubjectId,
                    Period5TeacherId = m.Period5TeacherId,
                    Period6SubjectId = m.Period6SubjectId,
                    Period6TeacherId = m.Period6TeacherId,
                    Period7SubjectId = m.Period7SubjectId,
                    Period7TeacherId = m.Period7TeacherId,
                    Period8SubjectId = m.Period8SubjectId,
                    Period8TeacherId = m.Period8TeacherId,
                    Period9SubjectId = m.Period9SubjectId,
                    Period9TeacherId = m.Period9TeacherId,
                    Period10SubjectId = m.Period10SubjectId,
                    Period10TeacherId = m.Period10TeacherId,
                    Date = m.Date,
                }).ToList()
            })
            .FirstOrDefault();

        if (timetable == null)
        {
            return Result<TimetableViewDto?>.FromNotFoundError(null);
        }

        return Result<TimetableViewDto?>.FromSuccess(timetable);
    }

    public async Task<Result<bool>> PublishAsync(int timeTableId, CancellationToken cancellationToken)
    {
        // Check if the timetable exists.
        var timetable = await _context.TimeTables
            .FirstOrDefaultAsync(t => t.Id == timeTableId, cancellationToken);

        if (timetable == null)
            return Result<bool>.FromValidationError(["Timetable not found"]);

        // Unpublish the existing timetable for the same academic year and stage.
        var existingPublishedTimetable = await _context.TimeTables
            .Where(t => t.AcademicYearId == timetable.AcademicYearId &&
                        t.AcademicStageId == timetable.AcademicStageId &&
                        t.Status == TimetableStatus.Published)
            .ToListAsync(cancellationToken);

        foreach (var existingTimetable in existingPublishedTimetable)
        {
            existingTimetable.Status = TimetableStatus.Draft;
        }

        // Publish the selected timetable.
        timetable.Status = TimetableStatus.Published;
        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.FromSuccess(true);
    }
}