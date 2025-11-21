using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.CustomValidations
{
    public class NolongpastDate: ValidationAttribute
    {
        private readonly int _minYear;

        public NolongpastDate(int minYear)
        {
            _minYear = minYear;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateOnly date)
            {
                if (date.Year < _minYear)
                {
                    return new ValidationResult($"Date cannot be earlier than {_minYear}.");
                }
            }

            return ValidationResult.Success;
        }
    }
}
