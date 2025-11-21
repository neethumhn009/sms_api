using SMSystem.Entity.ModelDTO.TeacherDTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.CustomValidations
{
    public class DateOfJoinAfterDOBAttribute : ValidationAttribute
    {
        private readonly int _minimumAge;

        public DateOfJoinAfterDOBAttribute(int minimumAge)
        {
            _minimumAge = minimumAge;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            // Get the DateOfJoin and DateOfBirth from the DTO
            var teacher = (CreateTeacherDTO)validationContext.ObjectInstance;
            var dateOfJoin = teacher.DateofJoin;
            var dateOfBirth = teacher.dob;

            // Ensure DateOfJoin is at least _minimumAge years after DateOfBirth
            var ageAtJoining = dateOfJoin.Year - dateOfBirth.Year;

            // Adjust for cases where DateOfJoin has not yet occurred this year
            if (dateOfJoin.Month < dateOfBirth.Month || (dateOfJoin.Month == dateOfBirth.Month && dateOfJoin.Day < dateOfBirth.Day))
            {
                ageAtJoining--;
            }

            if (ageAtJoining < _minimumAge)
            {
                return new ValidationResult($"Date of Joining must be at least {_minimumAge} years after Date of Birth.");
            }

            return ValidationResult.Success;
        }
    }
    public class JoinAfterDOBAttribute : ValidationAttribute
    {
        private readonly int _minimumAge;

        public JoinAfterDOBAttribute(int minimumAge)
        {
            _minimumAge = minimumAge;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            // Get the DateOfJoin and DateOfBirth from the DTO
            var teacher = (UpdateTeacherDto)validationContext.ObjectInstance;
            var dateOfJoin = teacher.DateofJoin;
            var dateOfBirth = teacher.dob;

            // Ensure DateOfJoin is at least _minimumAge years after DateOfBirth
            var ageAtJoining = dateOfJoin.Year - dateOfBirth.Year;

            // Adjust for cases where DateOfJoin has not yet occurred this year
            if (dateOfJoin.Month < dateOfBirth.Month || (dateOfJoin.Month == dateOfBirth.Month && dateOfJoin.Day < dateOfBirth.Day))
            {
                ageAtJoining--;
            }

            if (ageAtJoining < _minimumAge)
            {
                return new ValidationResult($"Date of Joining must be at least {_minimumAge} years after Date of Birth.");
            }

            return ValidationResult.Success;
        }
    }
}
