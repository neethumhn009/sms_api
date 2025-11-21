using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.CustomValidations
{
    public class NoLongFutureDateAttribute : ValidationAttribute
    {
        private readonly int _maxFutureYears;

        public NoLongFutureDateAttribute(int maxFutureYears = 100)
        {
            _maxFutureYears = maxFutureYears;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateTime date)
            {
                var maxAllowedDate = DateTime.Now.AddYears(_maxFutureYears);
                if (date > maxAllowedDate)
                {
                    return new ValidationResult($"The date cannot be more than {_maxFutureYears} years in the future.");
                }
            }
            return ValidationResult.Success;
        }
    }
}
