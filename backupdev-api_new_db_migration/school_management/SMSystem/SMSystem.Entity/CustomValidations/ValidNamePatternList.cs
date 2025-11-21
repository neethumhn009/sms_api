using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SMSystem.Entity.CustomValidations
{
    public class ValidNamePatternList : ValidationAttribute
    {
        private readonly string _validationPattern;

        public ValidNamePatternList(string validationPattern)
        {
            this._validationPattern = validationPattern;
        }
        public override bool IsValid(object? value)
        {
            // Explicitly check for null first
            if (value == null)
            {
                return false;
            }

            // Check if the value is a list of strings
            if (value is not IEnumerable<string> names)
            {
                return false;
            }

            // Validate each item in the list
            foreach (var name in names)
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    return true;
                }
                else if (!Regex.IsMatch(name, _validationPattern))
                {
                    return false;
                }
            }

            // If all names are valid, return success
            return true;
        }

    }
}
