using System.Security.Cryptography;
using System.Text;

namespace SMSystem.Services.Service.Utility
{
    public class PasswordGenerator
    {
        public static string GeneratePassword(int length = 12)
        {
            if (length < 8) throw new ArgumentException("Password length must be at least 8 characters.");

            const string lowerChars = "abcdefghijklmnopqrstuvwxyz";
            const string upperChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string digitChars = "1234567890";
            const string specialChars = "!@#$%^&*()_+";

            // Ensure at least one character of each required type
            var random = new Random();
            var password = new StringBuilder()
                .Append(lowerChars[random.Next(lowerChars.Length)])
                .Append(upperChars[random.Next(upperChars.Length)])
                .Append(digitChars[random.Next(digitChars.Length)])
                .Append(specialChars[random.Next(specialChars.Length)]);

            // Fill the remaining length with random characters from all valid sets
            const string allValidChars = lowerChars + upperChars + digitChars + specialChars;
            for (int i = password.Length; i < length; i++)
            {
                password.Append(allValidChars[random.Next(allValidChars.Length)]);
            }

            // Shuffle the password to randomize the order of the characters
            return ShuffleString(password.ToString());
        }

        private static string ShuffleString(string input)
        {
            var array = input.ToCharArray();
            var rng = new Random();
            for (int i = array.Length - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (array[i], array[j]) = (array[j], array[i]);
            }
            return new string(array);
        }
    }

}
