using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.CustomValidations
{
    public class SubjectValidation : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is List<string> list)
            {
                foreach (var item in list)
                {
                    // Regular Expression for validation of individual string.
                    var regex = new System.Text.RegularExpressions.Regex(@"^\d$");
                    if (!regex.IsMatch(item))
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
