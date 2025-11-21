using SMSystem.Entity.ModelDTO.ExpensesDTO;
using SMSystem.Entity.ModelDTO.PaymentTypeDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SMSystem.Services.Mappers
{
    public static class ExpensesMapper
    {
        public static GetExpensesDTO ToGetExpensesDTO(this Expenses expenses)
        {
            var AcademicYearData = expenses.AcademicYear is not null ? new AcademicYear
            {
                AcademicYearId = expenses.AcademicYear.AcademicYearId,
                StartDate = expenses.AcademicYear.StartDate,
                SchoolId = expenses.AcademicYear.SchoolId,
                EndDate = expenses.AcademicYear.EndDate,
                NumberofTerms =expenses.AcademicYear.NumberofTerms,
                IsCurrentlyActive = expenses.AcademicYear.IsCurrentlyActive,
                Description = expenses.AcademicYear.Description,
            } : new AcademicYear { AcademicYearId = 0 };



            return new GetExpensesDTO
            {
                ExpensesId = expenses.ExpensesId,
                SupplierName = expenses.SupplierName,
                Amount = expenses.Amount,
                Status = expenses.Status,
                Date = expenses.Date,
                Description = expenses.Description,
                AcademicYear = AcademicYearData.ToGetAcademicYearDTO(),
            };
        }
        public static Expenses ToCreateExpensesDTO(this CreateExpensesDTO expensesDTO)
        {

            return new Expenses
            {
                SupplierName = expensesDTO.SupplierName,
                Amount = expensesDTO.Amount,
                Status = expensesDTO.Status,
                Date = expensesDTO.Date,
                Description = expensesDTO.Description,
                SchoolId = expensesDTO.schoolId,
                AcademicYearId = expensesDTO.AcademicYearId
            };
        }   }
}
