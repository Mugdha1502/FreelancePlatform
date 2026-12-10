using System.Linq;

namespace FreelancePlatform.Helpers
{
    public static class ValidationHelper
    {
        public static bool IsValidUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            if (username.Length < 4 || username.Length > 20)
                return false;

            if (username.Contains(" "))
                return false;

            foreach (char c in username)
            {
                if (!char.IsLetterOrDigit(c) && c != '_' && c != '@')
                {
                    return false;
                }
            }

            return true;
        }

        public static bool IsValidPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            if (password.Length < 8 || password.Length > 12)
                return false;

            if (!password.Any(char.IsUpper))
                return false;

            if (!password.Any(char.IsLower))
                return false;

            return true;
        }
    }
}