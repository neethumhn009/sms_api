using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.CustomValidations
{
    public class RequiredNonEmptyListAttribute: ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            // Check if the value is null or not a list
            if (value is not List<string> list)
            {
                return false;
            }

            // Check if the list contains at least one item
            return list.Count > 0;
        }
    }
}
