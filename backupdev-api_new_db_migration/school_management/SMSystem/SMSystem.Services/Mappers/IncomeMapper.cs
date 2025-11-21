using SMSystem.Entity.ModelDTO.FeeTypeDTO;
using SMSystem.Entity.ModelDTO.IncomeDTO;
using SMSystem.Entity.ModelDTO.StudentDTO;
using SMSystem.Entity.Models;
using SMSystem.Mappers;
using SMSystem.Services.Mappers;

public static class IncomeMapper
{
    public static GetIncomeDTO ToGetIncomeDTO(this Income income)
    {
        return new GetIncomeDTO
        {
            IncomeId = income.IncomeId,
            Status = income.Status,
            Comment = income.Comment,
            Date = income.Date,
            ClassId = income.ClassId,
            DivisionId = income.DivisionId,
            FeeTypeId = income.FeeTypeId,  
            AcademicYearId = income.AcademicYearId,
            StudentId = income.StudentId,
            Class = income.Class != null ? new GetIncomeDTO.ClassDTO
            {
                ClassId = income.Class.ClassId,
                Name = income.Class.Name
            } : null!,
            Division = income.Division != null ? new GetIncomeDTO.DivisionDTO
            {
                DivisionId = income.Division.DivisionId,
                Name = income.Division.Name!
            } : null!,
            FeeType = income.FeeType != null ? new GetIncomeDTO.FeeTypeDTO
            {
                FeeTypeId = income.FeeType.AcademicYearId,
                //PaymentTypeId = income.FeeType.PaymentType.PaymentTypeId,
                //PaymentTypeName = income.FeeType.PaymentType.Name,
                //PaymentType = income.FeeType.PaymentType.Type,
            } : null!,
            AcademicYear = income.AcademicYear != null ? new GetIncomeDTO.AcademicYearDTO
            {
                AcademicYearId = income.AcademicYear.AcademicYearId,
                StartDate = income.AcademicYear.StartDate,
                EndDate = income.AcademicYear.EndDate
            } : null!,
            Student = income.Student != null ? new GetIncomeDTO.StudentDTO
            {
                StudentCodePrefix = income.Student.StudentCodePrefix,
                StudentCodeNumber = income.Student.StudentCodeNumber,
                FirstName = income.Student.FirstName,
                MiddleName = income.Student.MiddelName,
                LastName = income.Student.LastName,

            } : null!,


        };
    }

    public static Income ToCreateIncomeDTO(this CreateIncomeDTO incomeDto)
    {
        return new Income
        {
            FeeTypeId = incomeDto.FeeTypeId,
            ClassId = incomeDto.ClassId,
            DivisionId = incomeDto.DivisionId,
            StudentId = incomeDto.StudentId,
            AcademicYearId = incomeDto.AcademicYearId,
            Status = incomeDto.Status,
            Comment = incomeDto.Comment,
            Date = incomeDto.Date
        };
    }
}
