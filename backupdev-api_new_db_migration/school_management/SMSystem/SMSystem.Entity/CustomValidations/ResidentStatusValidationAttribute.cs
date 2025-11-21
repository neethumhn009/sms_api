using DocumentFormat.OpenXml.ExtendedProperties;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.StudentDTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using static QuestPDF.Helpers.Colors;

namespace SMSystem.Entity.CustomValidations
{
    public class ResidentStatusValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var student = (CreateStudentDTO)validationContext.ObjectInstance;
            var db = (ApplicationDbContext)validationContext.GetService(typeof(ApplicationDbContext))!;
            Console.WriteLine($"DEBUG: NationalityId received: {student.NationalityId}");
            Console.WriteLine($"DEBUG: ResidentStatusId received: {student.residentstatusId}");
            var nationalityName = db.Nationalities
                .Where(n => n.NationalityId == student.NationalityId)
                .Select(n => n.Name)
                .FirstOrDefault();
            Console.WriteLine($"DEBUG: Found nationalityName: {nationalityName ?? "NULL"}");

            if (nationalityName == null)
                return new ValidationResult("Invalid Nationality selected.");

            if (nationalityName.Equals("Indian", StringComparison.OrdinalIgnoreCase) && student.residentstatusId != null)
            {
                return new ValidationResult("Resident Status is only applicable for non-Indian nationalities.");
            }

            if (!nationalityName.Equals("Indian", StringComparison.OrdinalIgnoreCase) && student.residentstatusId == null)
            {
                return new ValidationResult("Resident Status is required for students with non-Indian nationality.");
            }

            return ValidationResult.Success;
        }
    }

    public class updateResidentStatusValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var student = (UpdateStudentDto)validationContext.ObjectInstance;
            var db = (ApplicationDbContext)validationContext.GetService(typeof(ApplicationDbContext))!;
            Console.WriteLine($"DEBUG: NationalityId received: {student.NationalityId}");
            Console.WriteLine($"DEBUG: ResidentStatusId received: {student.residentstatusId}");
            var nationalityName = db.Nationalities
                .Where(n => n.NationalityId == student.NationalityId)
                .Select(n => n.Name)
                .FirstOrDefault();
            Console.WriteLine($"DEBUG: Found nationalityName: {nationalityName ?? "NULL"}");

            if (nationalityName == null)
                return new ValidationResult("Invalid Nationality selected.");

            if (nationalityName.Equals("Indian", StringComparison.OrdinalIgnoreCase) && student.residentstatusId != null)
            {
                return new ValidationResult("Resident Status is only applicable for non-Indian nationalities.");
            }

            if (!nationalityName.Equals("Indian", StringComparison.OrdinalIgnoreCase) && student.residentstatusId == null)
            {
                return new ValidationResult("Resident Status is required for students with non-Indian nationality.");
            }

            return ValidationResult.Success;
        }
    }


}
