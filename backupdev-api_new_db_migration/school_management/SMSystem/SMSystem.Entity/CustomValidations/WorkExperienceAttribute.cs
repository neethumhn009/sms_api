using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace SMSystem.Entity.CustomValidations
{
    public class WorkExperienceAttribute : ValidationAttribute
    {
        // Regular expression to match duration in years and months, like "3 years", "5 years 2 months", "10 months"
        private static readonly Regex WorkExperienceRegex = new Regex(@"^(?:(\d+)\s*years?(\s*(\d+)\s*months?)?)?$", RegexOptions.IgnoreCase);

        public override bool IsValid(object value)
        {
            if (value == null) return true;

            if (value is string experience)
            {
                experience = experience.Trim();

                // If the experience is empty, it should be invalid
                if (string.IsNullOrWhiteSpace(experience))
                {
                    return false;
                }

                // Check if the experience string matches the desired format using the regex
                return WorkExperienceRegex.IsMatch(experience);
            }

            return false;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} must be in a valid format, e.g., '3 years', '2 years 6 months', or '1 month'.";
        }
    }
}
