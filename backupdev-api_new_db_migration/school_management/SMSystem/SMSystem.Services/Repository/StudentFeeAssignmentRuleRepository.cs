using Humanizer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.FeeAssignmentDTO;
using SMSystem.Entity.ModelDTO.StudentFeeAssignmentRuleDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class StudentFeeAssignmentRuleRepository : IStudentFeeAssignmentRuleRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StudentFeeAssignmentRuleRepository> _logger;

        public StudentFeeAssignmentRuleRepository(ApplicationDbContext context,
            ILogger<StudentFeeAssignmentRuleRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<StudentFeeAssignmentRule> AddAsync(StudentFeeAssignmentRule entity)
        {
            entity.Publish = false;

            foreach (var period in entity.StudentFeeAssignmentRulePeriods)
            {
                // Prefer FindAsync for fast primary-key lookup
                if (period.TermId != null)
                {
                    var term = await _context.AcademicTermSet.FindAsync(period.TermId);
                    if (term != null)
                    {
                        period.DueDate = term.DueDate;
                        period.OverDueDate = term.OverDueDate;
                        continue;
                    }
                }

                // Fallback: month-based calculation
                if (period.DueDate != null)
                {
                    var graceDays = period.GracePeriod ?? 0;
                    period.OverDueDate = period.DueDate.Value.AddDays(graceDays);
                }
                else
                {
                    period.OverDueDate = null;
                }

            }

            _context.StudentFeeAssignmentRuleSet.Add(entity);
            await _context.SaveChangesAsync();

            return entity;
        }



        public async Task<IEnumerable<StudentFeeAssignmentRule>> GetAllAsync(GetFeeAssignmentRuleFilter ruleFilter)
        {
            // ✅ Mandatory validation
            if (ruleFilter == null)
                throw new ArgumentNullException(nameof(ruleFilter));

            if (ruleFilter.SchoolId <= 0)
                throw new ArgumentException("SchoolId is required and must be greater than zero.");

            if (ruleFilter.AcademicYearId <= 0)
                throw new ArgumentException("AcademicYearId is required and must be greater than zero.");

            var query = _context.StudentFeeAssignmentRuleSet
                .Include(sf => sf.FeeCategory)
                .Include(sf => sf.AcademicYear)
                .Include(sf => sf.School)
                .Include(x => x.StudentFeeAssignmentRuleAdjusts)
                    .ThenInclude(s => s.FeeAdjustmentRule)
                .Include(x => x.StudentFeeAssignmentRuleFines)
                    .ThenInclude(s => s.StudentFeeFine)
                .Include(x => x.StudentFeeAssignmentRuleStages)
                    .ThenInclude(s => s.AcademicStage)
                .Include(x => x.StudentFeeAssignmentRulePeriods)
                    .ThenInclude(s => s.Term)
                .Include(x => x.StudentFeeAssignmentRulePeriods)
                    .ThenInclude(p => p.FeeAdjustmentType)
                .Include(x => x.StudentFeeAssignmentRuleClasses)
                    .ThenInclude(s => s.Class)
                 .Include(x => x.StudentFeeAssignmentRuleStreams)
                    .ThenInclude(s => s.StreamSchool)
                    .ThenInclude(ss =>ss.AcademicsStage)
                .Include(x => x.StudentFeeAssignmentRuleStudents)
                    .ThenInclude(s => s.Student)
                .Where(x => x.SchoolId == ruleFilter.SchoolId &&
                            x.AcademicYearId == ruleFilter.AcademicYearId &&
                            !x.IsDeleted);

            if (ruleFilter.AssignmentRule.HasValue)
                query = query.Where(x => x.AssignmentRule == ruleFilter.AssignmentRule);

            if (ruleFilter.Optional.HasValue)
                query = query.Where(x => x.FeeCategory.Optional == ruleFilter.Optional);

            if (ruleFilter.IsTeacherMarked.HasValue)
                query = query.Where(x => x.IsTeacherMarked == ruleFilter.IsTeacherMarked);

            return await query.ToListAsync();
        }



        public async Task<StudentFeeAssignmentRule?> GetByIdAsync(int id)
        {
            return await _context.StudentFeeAssignmentRuleSet
                .Include(sf => sf.FeeCategory)
                .Include(sf => sf.AcademicYear)
                .Include(sf => sf.School)
                .Include(x => x.StudentFeeAssignmentRuleAdjusts)
                    .ThenInclude(s => s.FeeAdjustmentRule)
                .Include(x => x.StudentFeeAssignmentRuleFines)
                    .ThenInclude(s => s.StudentFeeFine)
                .Include(x => x.StudentFeeAssignmentRuleStages)
                    .ThenInclude(s => s.AcademicStage)
                .Include(x => x.StudentFeeAssignmentRulePeriods)
                    .ThenInclude(s => s.Term)
                .Include(x => x.StudentFeeAssignmentRulePeriods)
                    .ThenInclude(p => p.FeeAdjustmentType)
                .Include(x => x.StudentFeeAssignmentRuleClasses)
                    .ThenInclude(s => s.Class)
                 .Include(x => x.StudentFeeAssignmentRuleStreams)
                    .ThenInclude(s => s.StreamSchool)
                    .ThenInclude(ss => ss.AcademicsStage)
                .Include(x => x.StudentFeeAssignmentRuleStudents)
                    .ThenInclude(s => s.Student)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.StudentFeeAssignmentRuleSet.FindAsync(id);
            if (entity == null)
                return false;

            if (entity.IsDeleted)
                return false;

            if (entity.Publish)
                return false;

            entity.IsDeleted = true;
            _context.StudentFeeAssignmentRuleSet.Update(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> PublishAsync(int ruleId)
        {
            _logger.LogInformation("Publishing Student Fee Assignment Rule {RuleId}", ruleId);

            // Load the rule with all related collections
            var rule = await _context.StudentFeeAssignmentRuleSet
                .Include(sf => sf.AcademicYear)
                .Include(r => r.StudentFeeAssignmentRulePeriods).ThenInclude(p => p.Term)
                .Include(r => r.StudentFeeAssignmentRuleAdjusts).ThenInclude(a => a.FeeAdjustmentRule).ThenInclude(fa => fa.FeeAdjustmentType)
                .Include(r => r.StudentFeeAssignmentRuleFines).ThenInclude(f => f.StudentFeeFine)
                .Include(r => r.StudentFeeAssignmentRuleClasses)
                .Include(r => r.StudentFeeAssignmentRuleStreams)
                .Include(r => r.StudentFeeAssignmentRuleStages)
                .Include(r => r.StudentFeeAssignmentRuleStudents)
                .FirstOrDefaultAsync(r => r.Id == ruleId && !r.IsDeleted);

            if (rule == null)
            {
                throw new InvalidOperationException("NOT_FOUND");
            }

            if (rule.Publish)
            {
                throw new InvalidOperationException("ALREADY_PUBLISHED");
            }

            if (!rule.IsActive)
            {
                throw new InvalidOperationException("INACTIVE");
            }


            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Mark rule as published
                rule.Publish = true;
                rule.PublishDate = DateOnly.FromDateTime(DateTime.Now);
                _context.StudentFeeAssignmentRuleSet.Update(rule);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Rule {RuleId} marked as published", ruleId);

                // Get all students applicable for this rule
                var students = await GetStudentsForRuleAsync(rule);
                if (!students.Any())
                {
                    _logger.LogWarning("No students found for Rule {RuleId}", ruleId);
                    await transaction.RollbackAsync();
                    return false;
                }

                _logger.LogInformation("{StudentCount} students found for Rule {RuleId}", students.Count, ruleId);

                var feeTransactions = new List<StudentFeeTransactionHeader>();
                var adjustmentTransactions = new List<StudentFeeAdjustmentTransaction>();
                var fineTransactions = new List<StudentFeeFineTransaction>();

                int frequencyCount = rule.StudentFeeAssignmentRulePeriods.Count;

                // Generate fee transactions
                foreach (var student in students)
                {
                    if (rule.StudentFeeAssignmentRulePeriods.Any(p => (p.Amount ?? 0m) > 0)) // but here depend on the adjust there is a change to be - ve ( eg: discount) how handle that 
                    {
                        foreach (var period in rule.StudentFeeAssignmentRulePeriods)
                        {
                            var termCode = period.Term?.TermName ?? "TF";
                            var trxId = $"{rule.AcademicYear.Description}-{termCode}-S{student.AdmissionNumber}";

                            var feeTransaction = new StudentFeeTransactionHeader
                            {
                                AcademicYearId = rule.AcademicYearId,
                                SchoolId = rule.SchoolId,
                                StudentId = student.StudentId,
                                TransactionId = trxId,
                                TransactionDate = DateTime.Now,
                                TransactionRule = rule.FeeAssignmentRuleName,
                                TransactionDescription = rule.Remarks,
                                FeeCategoryId = rule.FeeCategoryId,
                                FrequencyCount = frequencyCount,
                                TrasactionLineTermId = period.TermId,
                                TransactionLineDates = period.DueDate,
                                BaseAmount = period.Amount ?? 0m,
                                AdjustmentAmount = 0m,
                                FineAmount = 0m,
                                NetAmount = 0m,
                                PaidAmount = 0m,
                                NetBalanceAmount = 0m,
                                DueDate = period.DueDate ?? DateOnly.FromDateTime(DateTime.Now),
                                GracePeriodDate = period.OverDueDate ?? DateOnly.FromDateTime(DateTime.Now),
                                PaymentStatus = FeePaymentStatus.Pending,
                                Remarks = "Generated on publish",
                                IsActive = true,
                            };

                            feeTransactions.Add(feeTransaction);
                            _logger.LogInformation("Created fee transaction {TrxId} for student {StudentId}", trxId, student.StudentId);
                        }
                    }
                    else
                    {
                        var trxId = $"{rule.AcademicYearId}-ADJ-S{student.AdmissionNumber}";
                        decimal adjustmentAmount = 0m;

                        if (rule.StudentFeeAssignmentRulePeriods != null)
                        {
                            foreach (var period in rule.StudentFeeAssignmentRulePeriods)
                            {
                                if (period.Amount.HasValue)
                                {
                                    var baseAmt = period.Amount.Value;

                                    if (period.FeeAdjustmentType != null)
                                    {
                                        var adjType = period.FeeAdjustmentType.FeeAdjustType;
                                        var adjAmt = baseAmt;

                                        // Handle negative or positive adjustment
                                        switch (adjType)
                                        {
                                            case FeeAdjustType.Discount:
                                            case FeeAdjustType.Waiver:
                                                adjAmt = -Math.Abs(adjAmt);
                                                break;
                                            case FeeAdjustType.ExtraCharge:
                                            case FeeAdjustType.Correction:
                                                adjAmt = Math.Abs(adjAmt);
                                                break;
                                            case FeeAdjustType.RoundOff:
                                                adjAmt = Math.Round(adjAmt, 0);
                                                break;
                                        }

                                        adjustmentAmount += adjAmt;
                                    }
                                    else
                                    {
                                        adjustmentAmount += baseAmt;
                                    }
                                }
                            }
                        }


                        var feeTransaction = new StudentFeeTransactionHeader
                        {
                            AcademicYearId = rule.AcademicYearId,
                            SchoolId = rule.SchoolId,
                            StudentId = student.StudentId,
                            TransactionId = trxId,
                            TransactionDate = DateTime.Now,
                            TransactionRule = "Adjustment Only",
                            TransactionDescription = rule.Remarks,
                            FrequencyCount = 1,
                            BaseAmount = 0m,
                            AdjustmentAmount = adjustmentAmount,
                            FineAmount = 0m,
                            NetAmount = adjustmentAmount,
                            PaidAmount = 0m,
                            NetBalanceAmount = adjustmentAmount,
                            DueDate = DateOnly.FromDateTime(DateTime.Now),
                            GracePeriodDate = DateOnly.FromDateTime(DateTime.Now),
                            PaymentStatus = FeePaymentStatus.Pending,
                            Remarks = "Generated on publish",
                            IsActive = true,
                        };

                        feeTransactions.Add(feeTransaction);
                        _logger.LogInformation("Created adjustment-only transaction {TrxId} for student {StudentId}", trxId, student.StudentId);
                    }
                }

                await _context.StudentFeeTransactionHeaderSet.AddRangeAsync(feeTransactions);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Saved all fee transactions for Rule {RuleId}", ruleId);

                // Generate adjustments and fines
                foreach (var feeTransaction in feeTransactions)
                {
                    if (feeTransaction.BaseAmount > 0m)
                        AddAdjustments(rule, feeTransaction, frequencyCount, adjustmentTransactions);

                    AddFines(rule, feeTransaction, fineTransactions);
                }

                await _context.StudentFeeAdjustmentTransactionSet.AddRangeAsync(adjustmentTransactions);
                await _context.StudentFeeFineTransactionSet.AddRangeAsync(fineTransactions);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Saved all adjustment and fine transactions for Rule {RuleId}", ruleId);

                // Recalculate totals for header
                foreach (var trx in feeTransactions)
                {
                    trx.AdjustmentAmount = adjustmentTransactions
                        .Where(a => a.FeeTransactionHeaderId == trx.Id && a.IsActive)
                        .Sum(a => a.AdjustmentAmount);

                    trx.FineAmount = fineTransactions
                        .Where(f => f.FeeTransactionHeaderId == trx.Id && f.IsActive)
                        .Sum(f => f.FineAmount);

                    trx.NetAmount = trx.BaseAmount + trx.AdjustmentAmount + trx.FineAmount;
                    trx.NetBalanceAmount = trx.NetAmount - trx.PaidAmount;
                }

                _context.StudentFeeTransactionHeaderSet.UpdateRange(feeTransactions);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                _logger.LogInformation("Successfully published Rule {RuleId}", ruleId);

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error while publishing Rule {RuleId}", ruleId);
                throw;
            }
        }

        private async Task<List<Student>> GetStudentsForRuleAsync(StudentFeeAssignmentRule rule)
        {
            // Collect all possible student sources
            var studentIds = rule.StudentFeeAssignmentRuleStudents?
                .Select(s => s.StudentId)
                .ToList() ?? new List<int>();

            var classIds = rule.StudentFeeAssignmentRuleClasses?
                .Select(s => s.ClassId)
                .ToList() ?? new List<int>();

            var stageIds = rule.StudentFeeAssignmentRuleStages?
                .Select(s => s.AcademicStageId)
                .ToList() ?? new List<int>();

            var streamIds = rule.StudentFeeAssignmentRuleStreams?
               .Select(s => s.StreamId)
               .ToList() ?? new List<int>();

            // Query all active students that match any of these filters
            var studentsQuery = _context.Students
                .Where(s => !s.IsDeleted);

            // Include directly assigned students
            if (studentIds.Any())
                studentsQuery = studentsQuery.Where(s => studentIds.Contains(s.StudentId));

            // Include students assigned via class IDs
            if (classIds.Any())
                studentsQuery = studentsQuery
                    .Union(_context.Students.Where(s => classIds.Contains(s.ClassId.Value) && !s.IsDeleted));

            // Include students assigned via stage IDs (through their class)
            if (stageIds.Any())
                studentsQuery = studentsQuery
                    .Union(_context.Students
                        .Where(s => s.Class != null &&
                                    stageIds.Contains(s.Class.ClassId) &&
                                    !s.IsDeleted));

            if (streamIds.Any())
                studentsQuery = studentsQuery
                    .Union(_context.Students
                        .Where(s => s.StreamSchool != null &&
                                    streamIds.Contains(s.StreamSchool.Id) &&
                                    !s.IsDeleted));

            // Execute and remove duplicates
            var students = await studentsQuery.Distinct().ToListAsync();

            return students;
        }




        private void AddAdjustments(
      StudentFeeAssignmentRule rule,
      StudentFeeTransactionHeader feeTransaction,
      int frequencyCount,
      List<StudentFeeAdjustmentTransaction> adjustmentTransactions)
        {
            foreach (var adj in rule.StudentFeeAssignmentRuleAdjusts)
            {
                decimal adjAmount = CalculateAdjustmentAmount(adj, feeTransaction.BaseAmount, frequencyCount);

                // Convert DateOnly to DateTime
                var applicationFrom = adj.FeeAdjustmentRule.StartDate.Value.ToDateTime(TimeOnly.MinValue);
                var applicationTo = adj.FeeAdjustmentRule.EndDate.Value.ToDateTime(TimeOnly.MinValue);

                // Determine if active (today within range)
                bool isActive = DateTime.Today >= applicationFrom && DateTime.Today <= applicationTo;

                adjustmentTransactions.Add(new StudentFeeAdjustmentTransaction
                {
                    TransactionAdjustId = feeTransaction.TransactionId,
                    FeeTransactionHeaderId = feeTransaction.Id,
                    StudentAdjustmentId = adj.AdjustId,
                    TransactionLineRule = feeTransaction.TransactionRule,
                    AdjustmentAmount = adjAmount,
                    AdjustmentPercentange = feeTransaction.BaseAmount * (adj.FeeAdjustmentRule.Percentage ?? 0) / 100m,
                    AdjustmentStatus = AdjustmentStatus.Pending,
                    ApplicationFrom = applicationFrom,
                    ApplicationTo = applicationTo,
                    Remarks = "Generated on publish",
                    IsActive = isActive
                });
            }
        }



        private void AddFines(
    StudentFeeAssignmentRule rule,
    StudentFeeTransactionHeader feeTransaction,
    List<StudentFeeFineTransaction> fineTransactions)
        {
            foreach (var fine in rule.StudentFeeAssignmentRuleFines)
            {
                decimal fineAmount = fine.StudentFeeFine.Amount ?? 0m;

                // Apply percentage if defined
                if (fine.StudentFeeFine.Percentage.HasValue)
                    fineAmount += feeTransaction.BaseAmount * fine.StudentFeeFine.Percentage.Value / 100m;

                // ✅ Apply MaxLimit cap
                if (fine.StudentFeeFine.MaxLimit.HasValue && fineAmount > fine.StudentFeeFine.MaxLimit.Value)
                    fineAmount = fine.StudentFeeFine.MaxLimit.Value;

                // Convert due date + DayFromDue to actual fine application date
                var fineDate = feeTransaction.DueDate.AddDays(fine.StudentFeeFine.DayFromDue + 1);

                // Handle null StartDate and EndDate logic
                DateTime? start = fine.StudentFeeFine.StartDate?.ToDateTime(TimeOnly.MinValue);
                DateTime? end = fine.StudentFeeFine.EndDate?.ToDateTime(TimeOnly.MinValue);

                bool isActive = false;

                if (start == null && end == null)
                {
                    // Fine valid only after fineDate
                    isActive = DateTime.Today >= fineDate.ToDateTime(TimeOnly.MinValue);
                }
                else
                {
                    // Start and/or End provided → normal date range check
                    var fromDate = start ?? DateTime.MinValue;
                    var toDate = end ?? DateTime.MaxValue;
                    isActive = DateTime.Today >= fromDate && DateTime.Today <= toDate;
                }



                fineTransactions.Add(new StudentFeeFineTransaction
                {
                    TransactionFineId = feeTransaction.TransactionId,
                    FeeTransactionHeaderId = feeTransaction.Id,
                    StudentFineId = fine.FineId,
                    TransactionLineRule = feeTransaction.TransactionRule,
                    FineAmount = fineAmount,
                    FinePercentange = feeTransaction.BaseAmount * (fine.StudentFeeFine.Percentage ?? 0) / 100m,
                    FineDate = feeTransaction.DueDate.AddDays(fine.StudentFeeFine.DayFromDue),
                    FineStatus = FineStatus.Pending,
                    ApplicationFrom = start,
                    ApplicationTo = end,
                    Remarks = "Generated on publish",
                    IsActive = isActive
                });
            }
        }


        private decimal CalculateAdjustmentAmount(StudentFeeAssignmentRuleAdjust adj, decimal baseAmount, int frequencyCount)
        {
            decimal adjAmount = 0m;
            if (adj.FeeAdjustmentRule.Amount.HasValue)
                adjAmount += adj.FeeAdjustmentRule.Amount.Value / frequencyCount;
            if (adj.FeeAdjustmentRule.Percentage.HasValue)
                adjAmount += baseAmount * adj.FeeAdjustmentRule.Percentage.Value / 100m;

            switch (adj.FeeAdjustmentRule.FeeAdjustmentType.FeeAdjustType)
            {
                case FeeAdjustType.Discount:
                case FeeAdjustType.Waiver:
                    adjAmount = -Math.Abs(adjAmount);
                    break;
                case FeeAdjustType.ExtraCharge:
                case FeeAdjustType.Correction:
                    adjAmount = Math.Abs(adjAmount);
                    break;
                case FeeAdjustType.RoundOff:
                    adjAmount = Math.Round(adjAmount, 0);
                    break;
            }
            return adjAmount;
        }

        public async Task<StudentFeeAssignmentRule?> UpdateAsync(StudentFeeAssignmentRuleUpdateDto dto)
        {
            // Get existing entity with all related data
            var existingEntity = await _context.StudentFeeAssignmentRuleSet
                .Include(x => x.StudentFeeAssignmentRuleStudents)
                .Include(x => x.StudentFeeAssignmentRuleClasses)
                .Include(x => x.StudentFeeAssignmentRuleStages)
                .Include(x => x.StudentFeeAssignmentRulePeriods)
                .Include(x => x.StudentFeeAssignmentRuleAdjusts)
                .Include(x => x.StudentFeeAssignmentRuleFines)
                .FirstOrDefaultAsync(x => x.Id == dto.Id);

            if (existingEntity == null)
                return null;

            // Update main entity properties
            UpdateMainEntity(existingEntity, dto);

            // Update nested collections
            await UpdateNestedCollectionsAsync(existingEntity, dto);

            // Process periods (similar to create logic)
            await ProcessPeriodsAsync(existingEntity.StudentFeeAssignmentRulePeriods);

            _context.StudentFeeAssignmentRuleSet.Update(existingEntity);
            await _context.SaveChangesAsync();

            return existingEntity;
        }

        private void UpdateMainEntity(StudentFeeAssignmentRule entity, StudentFeeAssignmentRuleUpdateDto dto)
        {
            entity.SchoolId = dto.SchoolId;
            entity.AcademicYearId = dto.AcademicYearId;
            entity.FeeAssignmentRuleName = dto.FeeAssignmentRuleName;
            entity.AssignmentRule = dto.AssignmentRule;
            entity.FeeCategoryId = dto.FeeCategoryId;
            entity.AssignmentApplicable = dto.AssignmentApplicable;
            entity.PublishDate = dto.PublishDate;
            entity.Remarks = dto.Remarks;
            entity.IsActive = dto.IsActive;
        }

        private async Task UpdateNestedCollectionsAsync(StudentFeeAssignmentRule entity, StudentFeeAssignmentRuleUpdateDto dto)
        {
            // Update Students
            await UpdateCollectionAsync(
                entity.StudentFeeAssignmentRuleStudents,
                dto.Students,
                (existing, newItem) => existing.StudentId == newItem.StudentId,
                newItem => new StudentFeeAssignmentRuleStudent { StudentId = newItem.StudentId },
                item => item.Id
            );

            // Update Classes
            await UpdateCollectionAsync(
                entity.StudentFeeAssignmentRuleClasses,
                dto.Classes,
                (existing, newItem) => existing.ClassId == newItem.ClassId,
                newItem => new StudentFeeAssignmentRuleClass { ClassId = newItem.ClassId },
                item => item.Id
            );

            await UpdateCollectionAsync(
                entity.StudentFeeAssignmentRuleStreams,
                dto.Streams,
                (existing, newItem) => existing.StreamId == newItem.StreamId,
                newItem => new StudentFeeAssignmentRuleStream { StreamId = newItem.StreamId },
                item => item.Id
            );

            // Update Stages
            await UpdateCollectionAsync(
                entity.StudentFeeAssignmentRuleStages,
                dto.Stages,
                (existing, newItem) => existing.AcademicStageId == newItem.AcademicStageId,
                newItem => new StudentFeeAssignmentRuleStage { AcademicStageId = newItem.AcademicStageId },
                item => item.Id
            );

            // Update Adjustments
            await UpdateCollectionAsync(
                entity.StudentFeeAssignmentRuleAdjusts,
                dto.Adjustments,
                (existing, newItem) => existing.AdjustId == newItem.AdjustId,
                newItem => new StudentFeeAssignmentRuleAdjust { AdjustId = newItem.AdjustId },
                item => item.Id
            );

            // Update Fines
            await UpdateCollectionAsync(
                entity.StudentFeeAssignmentRuleFines,
                dto.Fines,
                (existing, newItem) => existing.FineId == newItem.FineId,
                newItem => new StudentFeeAssignmentRuleFine { FineId = newItem.FineId },
                item => item.Id
            );

            // Update Periods (special handling due to complex properties)
            await UpdatePeriodsCollectionAsync(entity.StudentFeeAssignmentRulePeriods, dto.Periods);
        }

        private async Task UpdateCollectionAsync<TEntity, TDto>(
            ICollection<TEntity> existingCollection,
            List<TDto>? newDtos,
            Func<TEntity, TDto, bool> matchPredicate,
            Func<TDto, TEntity> createEntity,
            Func<TDto, int?> getId)
            where TEntity : class
            where TDto : class
        {
            if (newDtos == null)
            {
                existingCollection.Clear();
                return;
            }

            var toRemove = existingCollection
                .Where(existing => !newDtos.Any(newItem => matchPredicate(existing, newItem)))
                .ToList();

            foreach (var item in toRemove)
            {
                existingCollection.Remove(item);
                _context.Entry(item).State = EntityState.Deleted;
            }

            foreach (var dto in newDtos)
            {
                var existingItem = existingCollection.FirstOrDefault(existing => matchPredicate(existing, dto));

                if (existingItem == null)
                {
                    var newEntity = createEntity(dto);
                    existingCollection.Add(newEntity);
                }
                // If existing item found and it has an ID, it will be updated automatically via change tracking
            }
        }

        private async Task UpdatePeriodsCollectionAsync(
            ICollection<StudentFeeAssignmentRulePeriod> existingPeriods,
            List<StudentFeeAssignmentRulePeriodUpdateDto>? newPeriods)
        {
            if (newPeriods == null)
            {
                existingPeriods.Clear();
                return;
            }

            var toRemove = existingPeriods
                .Where(existing => !newPeriods.Any(newItem =>
                    newItem.Id.HasValue && newItem.Id == existing.Id))
                .ToList();

            foreach (var item in toRemove)
            {
                existingPeriods.Remove(item);
                _context.Entry(item).State = EntityState.Deleted;
            }

            foreach (var periodDto in newPeriods)
            {
                StudentFeeAssignmentRulePeriod periodEntity;

                if (periodDto.Id.HasValue)
                {
                    // Update existing period
                    periodEntity = existingPeriods.FirstOrDefault(x => x.Id == periodDto.Id.Value);
                    if (periodEntity != null)
                    {
                        UpdatePeriodEntity(periodEntity, periodDto);
                    }
                    else
                    {
                        // ID provided but not found - treat as new
                        periodEntity = CreatePeriodEntity(periodDto);
                        existingPeriods.Add(periodEntity);
                    }
                }
                else
                {
                    // New period
                    periodEntity = CreatePeriodEntity(periodDto);
                    existingPeriods.Add(periodEntity);
                }
            }
        }

        private void UpdatePeriodEntity(StudentFeeAssignmentRulePeriod entity, StudentFeeAssignmentRulePeriodUpdateDto dto)
        {
            entity.TermId = dto.TermId;
            entity.Year = dto.Year;
            entity.Month = dto.Month;
            entity.Amount = dto.Amount;
            entity.AdjustTypeId = dto.AdjustTypeId;
            entity.GracePeriod = dto.GracePeriod;
            entity.DueDate = dto.DueDate;
            entity.OverDueDate = dto.OverDueDate;
        }

        private StudentFeeAssignmentRulePeriod CreatePeriodEntity(StudentFeeAssignmentRulePeriodUpdateDto dto)
        {
            return new StudentFeeAssignmentRulePeriod
            {
                TermId = dto.TermId,
                Year = dto.Year,
                Month = dto.Month,
                Amount = dto.Amount,
                AdjustTypeId = dto.AdjustTypeId,
                GracePeriod = dto.GracePeriod,
                DueDate = dto.DueDate,
                OverDueDate = dto.OverDueDate
            };
        }

        private async Task ProcessPeriodsAsync(ICollection<StudentFeeAssignmentRulePeriod> periods)
        {
            foreach (var period in periods)
            {
                if (period.TermId != null)
                {
                    var term = await _context.AcademicTermSet.FindAsync(period.TermId);
                    if (term != null)
                    {
                        period.DueDate = term.DueDate;
                        period.OverDueDate = term.OverDueDate;
                        continue;
                    }
                }

                if (period.DueDate != null)
                {
                    var graceDays = period.GracePeriod ?? 0;
                    period.OverDueDate = period.DueDate.Value.AddDays(graceDays);
                }
                else
                {
                    period.OverDueDate = null;
                }
            }
        }

        public async Task AssignStudentsToRulesAsync(AssignStudentsToRuleRequestDto request)
        {
            foreach (var assignment in request.Assignments)
            {
                var rule = await _context.StudentFeeAssignmentRuleSet
                    .Include(x => x.StudentFeeAssignmentRuleStudents)
                    .FirstOrDefaultAsync(x => x.Id == assignment.RuleId);

                if (rule == null) continue;

                // Remove students not in new list
                var toRemove = rule.StudentFeeAssignmentRuleStudents
                    .Where(s => !assignment.StudentIds.Contains(s.StudentId))
                    .ToList();
                _context.StudentFeeAssignmentRuleStudentSet.RemoveRange(toRemove);

                // Add new students
                var existingIds = rule.StudentFeeAssignmentRuleStudents.Select(s => s.StudentId).ToList();
                var toAdd = assignment.StudentIds
                    .Where(sid => !existingIds.Contains(sid))
                    .Select(sid => new StudentFeeAssignmentRuleStudent
                    {
                        StudentFeeAssignmentRuleId = rule.Id,
                        StudentId = sid
                    }).ToList();

                await _context.StudentFeeAssignmentRuleStudentSet.AddRangeAsync(toAdd);
                rule.IsTeacherMarked = true;
            }

            await _context.SaveChangesAsync();
        }

        public async Task UpdateAssignStudentsToRulesAsync(UpdateAssignStudentsToRuleRequestDto request)
        {
            if (request == null || request.UpdateAssignments == null || !request.UpdateAssignments.Any())
                return;

            foreach (var assignment in request.UpdateAssignments)
            {
                var rule = await _context.StudentFeeAssignmentRuleSet
                    .Include(x => x.StudentFeeAssignmentRuleStudents)
                    .FirstOrDefaultAsync(x => x.Id == assignment.RuleId);

                if (rule == null)
                    continue;

                // Students currently linked to rule
                var existingStudentIds = rule.StudentFeeAssignmentRuleStudents
                    .Select(x => x.StudentId)
                    .ToList();

                // Students to remove (those NOT in new request)
                var toRemove = rule.StudentFeeAssignmentRuleStudents
                    .Where(x => !assignment.StudentIds.Contains(x.StudentId))
                    .ToList();

                if (toRemove.Any())
                    _context.StudentFeeAssignmentRuleStudentSet.RemoveRange(toRemove);

                // Students to add (new ones not previously assigned)
                var toAdd = assignment.StudentIds
                    .Where(id => !existingStudentIds.Contains(id))
                    .Select(id => new StudentFeeAssignmentRuleStudent
                    {
                        StudentFeeAssignmentRuleId = assignment.RuleId,
                        StudentId = id
                    })
                    .ToList();

                if (toAdd.Any())
                    await _context.StudentFeeAssignmentRuleStudentSet.AddRangeAsync(toAdd);

                rule.IsTeacherMarked = true;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<List<StudentFeeAssignmentRule>> GetByAcademicYearAndIdsAsync(int academicYearId, List<int> ruleIds)
        {
            return await _context.StudentFeeAssignmentRuleSet
                .Include(x => x.StudentFeeAssignmentRulePeriods)
                .Include(x => x.StudentFeeAssignmentRuleStudents)
                .Include(x => x.StudentFeeAssignmentRuleAdjusts)
                .Include(x => x.StudentFeeAssignmentRuleFines)
                .Include(x => x.StudentFeeAssignmentRuleStages)
                .Include(x => x.StudentFeeAssignmentRuleClasses)
                .Include(x => x.StudentFeeAssignmentRuleStreams)
                .Where(x => x.AcademicYearId == academicYearId && ruleIds.Contains(x.Id))
                .ToListAsync();
        }

        public async Task AddRangeAsync(IEnumerable<StudentFeeAssignmentRule> entities)
        {
            foreach (var entity in entities)
            {
                entity.IsTeacherMarked = true;
            }
            await _context.StudentFeeAssignmentRuleSet.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int feeCategoryId, int termId, int? excludeId = null)
        {
            return await _context.StudentFeeAssignmentRuleSet
                .AnyAsync(r =>
                    r.FeeCategoryId == feeCategoryId &&
                    r.StudentFeeAssignmentRulePeriods.Any(p => p.TermId == termId) &&
                    (excludeId == null || r.Id != excludeId));
        }   

    }
}
