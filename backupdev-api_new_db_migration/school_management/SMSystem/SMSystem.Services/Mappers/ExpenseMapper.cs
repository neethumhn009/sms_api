using SMSystem.Entity.ModelDTO.ExpenseDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class ExpenseMapper
    {
        public static Expense ToEntity(CreateExpenseRequest request)
        {
            return new Expense
            {
                SchoolId = request.SchoolId,
                AcademicYearId = request.AcademicYearId,
                EntityType = request.ExpenseEntity,
                ExpenseName = request.ExpenseName,
                ExpenseDate = request.ExpenseDate,
                InvoiceNo = request.InvoiceNo,
                Note = request.Note,

                ExpenseDetails = request.ExpenseDetails.Select(d => new ExpenseDetails
                {
                    CategoryId = d.CategoryId,
                    Description = d.Description,
                    ExpenseType = d.ExpenseType,
                    Amount = d.Amount,
                    Tax = d.Tax,
                    TotalAmount = d.TotalAmount
                }).ToList()
            };
        }


        public static ExpenseResponse ToResponseDto(Expense entity)
        {
            return new ExpenseResponse
            {
                Id = entity.Id,
                ExpenseId = entity.ExpenseId,
                SchoolId = entity.SchoolId,
                AcademicYearId = entity.AcademicYearId,
                ExpenseEntity = entity.EntityType,
                Entity = entity.EntityType.ToString(),
                ExpenseName = entity.ExpenseName,
                ExpenseDate = entity.ExpenseDate,
                InvoiceNo = entity.InvoiceNo,
                Note = entity.Note,
                ReceiptFile = entity.ReceiptFile,
                ExpenseDetails = entity.ExpenseDetails.Select(d => new ExpenseDetailResponse
                {
                    Id = d.Id,
                    CategoryId = d.CategoryId,
                    Description = d.Description,
                    ExpenseType = d.ExpenseType,
                    Type = d.ExpenseType.ToString(),
                    Amount = d.Amount,
                    Tax = d.Tax,
                    TotalAmount = d.TotalAmount
                }).ToList()
            };
        }

        public static ExpenseDto ToDto(Expense entity)
        {
            return new ExpenseDto
            {
                Id = entity.Id,
                ExpenseId = entity.ExpenseId,
                SchoolId = entity.SchoolId,
                School = entity.School?.SchoolName,
                AcademicYearId = entity.AcademicYearId,
                AcademicYear = entity.AcademicYear?.Description,
                ExpenseEntity = entity.EntityType,
                Entity = entity.EntityType.ToString(),
                ExpenseName = entity.ExpenseName,
                ExpenseDate = entity.ExpenseDate,
                InvoiceNo = entity.InvoiceNo,
                Note = entity.Note,
                ReceiptFile = entity.ReceiptFile,
                ExpenseDetails = entity.ExpenseDetails.Select(d => new ExpenseDetailDto
                {
                    Id = d.Id,
                    CategoryId = d.CategoryId,
                    CategoryName = d.ExpenseCategory?.CategoryName,
                    Description = d.Description,
                    ExpenseType = d.ExpenseType,
                    Type = d.ExpenseType.ToString(),
                    Amount = d.Amount,
                    Tax = d.Tax,
                    TotalAmount = d.TotalAmount
                }).ToList()
            };
        }


        public static List<ExpenseDto> ToDtoList(List<Expense> entities)
        {
            return entities.Select(ToDto).ToList();
        }

        public static void UpdateEntity(Expense entity, UpdateExpenseRequest request)
        {
            entity.SchoolId = request.SchoolId;
            entity.AcademicYearId = request.AcademicYearId;
            entity.EntityType = request.ExpenseEntity;
            entity.ExpenseName = request.ExpenseName;
            entity.ExpenseDate = request.ExpenseDate;
            entity.Note = request.Note;
            entity.InvoiceNo = request.InvoiceNo;
        }
       
    }
}
