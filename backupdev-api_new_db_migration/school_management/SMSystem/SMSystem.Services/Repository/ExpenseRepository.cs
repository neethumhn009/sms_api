using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ExpenseDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly ApplicationDbContext _context;

        public ExpenseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Expense> AddAsync(Expense entity)
        {
            entity.ExpenseId = await GenerateExpenseIdAsync();
            _context.ExpenseSet.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<List<Expense>> GetAllAsync(int schoolId,ExpenseFilter filter = null)
        {
            var query = _context.ExpenseSet
                .Include(e => e.ExpenseDetails)
                .ThenInclude(e => e.ExpenseCategory)
                .Include(e => e.School)
                .Include(e => e.AcademicYear)
                .Where(e => e.SchoolId == schoolId && !e.IsDeleted)
                .AsQueryable();

            if (filter.CategoryId.HasValue)
            {
                query = query.Where(e =>
                    e.ExpenseDetails.Any(d => d.CategoryId == filter.CategoryId.Value));
            }
            if (filter.AcademicYearId.HasValue)
            {
                query = query.Where(x => x.AcademicYearId == filter.AcademicYearId.Value);
            }
           
            if (filter.ToDate.HasValue)
            {
                query = query.Where(e => e.ExpenseDate <= filter.ToDate.Value);
            }

            return await query.AsNoTracking().ToListAsync();
        }


        public async Task<Expense?> GetByIdAsync(int id)
        {
            return await _context.ExpenseSet
                .Include(e => e.ExpenseDetails)
                    .ThenInclude(e => e.ExpenseCategory)
                .Include(e => e.School)
                .Include(e => e.AcademicYear)
                .Where(e => !e.IsDeleted && e.Id == id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<Expense> UpdateAsync(Expense entity, List<UpdateExpenseDetailRequest> details)
        {
            // Load existing details from DB
            var existingDetails = await _context.ExpenseDetailSet
                .Where(d => d.ExpenseId == entity.Id && !d.IsDeleted) 
                .ToListAsync();

            foreach (var detailRequest in details)
            {
                if (detailRequest.Id.HasValue)
                {
                    var existingDetail = existingDetails
                        .FirstOrDefault(d => d.Id == detailRequest.Id.Value);

                    if (existingDetail != null)
                    {
                        existingDetail.CategoryId = detailRequest.CategoryId;
                        existingDetail.Description = detailRequest.Description;
                        existingDetail.ExpenseType = detailRequest.ExpenseType;
                        existingDetail.Amount = detailRequest.Amount;
                        existingDetail.Tax = detailRequest.Tax;
                        existingDetail.TotalAmount = detailRequest.TotalAmount;
                        existingDetails.Remove(existingDetail); 
                    }
                    else
                    {
                        //  Add new detail if ID not found
                        entity.ExpenseDetails.Add(new ExpenseDetails
                        {
                            ExpenseId = entity.Id,
                            CategoryId = detailRequest.CategoryId,
                            Description = detailRequest.Description,
                            ExpenseType = detailRequest.ExpenseType,
                            Amount = detailRequest.Amount,
                            Tax = detailRequest.Tax,
                            TotalAmount = detailRequest.TotalAmount
                        });
                    }
                }
                else
                {
                    //  Add new detail (no ID)
                    entity.ExpenseDetails.Add(new ExpenseDetails
                    {
                        ExpenseId = entity.Id,
                        CategoryId = detailRequest.CategoryId,
                        Description = detailRequest.Description,
                        ExpenseType = detailRequest.ExpenseType,
                        Amount = detailRequest.Amount,
                        Tax = detailRequest.Tax,
                        TotalAmount = detailRequest.TotalAmount
                    });
                }
            }

            foreach (var toRemove in existingDetails)
            {
                toRemove.IsDeleted = true;
                toRemove.DeletedDate = DateTime.UtcNow; 
            }
            // 🔹 Important: Avoid duplicate tracking
            _context.Entry(entity).State = EntityState.Modified;
            _context.Entry(entity).Property(e => e.AcademicYearId).IsModified = true;
            _context.Entry(entity).Property(e => e.SchoolId).IsModified = true;

            _context.ExpenseSet.Update(entity);
            await _context.SaveChangesAsync();

            return entity;
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.ExpenseSet
                .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);

            if (existing == null)
                return false;

            // Soft delete
            existing.IsDeleted = true;
            _context.ExpenseSet.Update(existing);
            await _context.SaveChangesAsync();

            return true;
        }

        private async Task<string> GenerateExpenseIdAsync()
        {
            var lastExpense = await _context.ExpenseSet
                .OrderByDescending(e => e.Id) 
                .FirstOrDefaultAsync();

            int nextNumber = 1;

            if (lastExpense != null && !string.IsNullOrEmpty(lastExpense.ExpenseId))
            {
                var numericPart = lastExpense.ExpenseId.Substring(3); 
                if (int.TryParse(numericPart, out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }

            return $"EXP{nextNumber:D5}";
        }
    }
}
