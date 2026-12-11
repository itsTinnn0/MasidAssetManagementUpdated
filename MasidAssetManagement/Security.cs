using System.Globalization;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace MasidAssetManagement
{
    public static class Security
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100_000;

        public static readonly string[] SecurityQuestions =
        {
            "What was the name of your first pet?",
            "What is your mother's maiden name?",
            "What was the name of your elementary school?",
            "In what city or town were you born?",
            "What was your childhood nickname?",
            "What is the name of your favorite teacher?"
        };

        private static readonly HashSet<string> CommonPasswords = new(StringComparer.OrdinalIgnoreCase)
        {
            "password1", "password123", "12345678a", "a12345678", "qwerty123", "admin1234",
            "welcome123", "iloveyou1", "masid1234", "letmein123", "abc12345", "password12"
        };

        public static void HashSecret(string secret, out string hash, out string salt)
        {
            byte[] saltBytes = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hashBytes = Rfc2898DeriveBytes.Pbkdf2(secret, saltBytes, Iterations, HashAlgorithmName.SHA256, HashSize);
            salt = Convert.ToBase64String(saltBytes);
            hash = Convert.ToBase64String(hashBytes);
        }

        public static bool VerifySecret(string secret, string? hash, string? salt)
        {
            if (string.IsNullOrEmpty(hash) || string.IsNullOrEmpty(salt))
            {
                // Burn the same amount of time so "unknown user" is not distinguishable by speed.
                Rfc2898DeriveBytes.Pbkdf2(secret, new byte[SaltSize], Iterations, HashAlgorithmName.SHA256, HashSize);
                return false;
            }

            try
            {
                byte[] saltBytes = Convert.FromBase64String(salt);
                byte[] expected = Convert.FromBase64String(hash);
                if (expected.Length == 0)
                {
                    return false;
                }

                byte[] actual = Rfc2898DeriveBytes.Pbkdf2(secret, saltBytes, Iterations, HashAlgorithmName.SHA256, expected.Length);
                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public static string NormalizeName(string? input)
        {
            return Regex.Replace((input ?? string.Empty).Trim(), @"\s+", " ");
        }

        public static string NormalizeAnswer(string? input)
        {
            return NormalizeName(input).ToLowerInvariant();
        }

        public static string? ValidateUsername(string username)
        {
            if (!Regex.IsMatch(username, @"^[A-Za-z0-9._]{4,30}$"))
            {
                return "Username must be 4-30 characters and may only contain letters, numbers, dots and underscores.";
            }
            return null;
        }

        public static string? ValidateFullName(string fullName)
        {
            if (fullName.Length < 2 || fullName.Length > 100)
            {
                return "Full name must be between 2 and 100 characters.";
            }
            if (!Regex.IsMatch(fullName, @"^[\p{L}\p{N} .,'\-]+$") || !Regex.IsMatch(fullName, @"\p{L}"))
            {
                return "Full name may only contain letters, numbers, spaces and . , ' -";
            }
            return null;
        }

        public static string? ValidatePassword(string password, string? username = null)
        {
            if (string.IsNullOrEmpty(password))
            {
                return "Password is required.";
            }
            if (password.Length < 8)
            {
                return "Password must be at least 8 characters long.";
            }
            if (password.Length > 64)
            {
                return "Password must not be longer than 64 characters.";
            }
            if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
            {
                return "Password must contain at least one letter and one number.";
            }
            if (password != password.Trim())
            {
                return "Password must not start or end with a space.";
            }
            if (!string.IsNullOrEmpty(username) && password.Contains(username, StringComparison.OrdinalIgnoreCase))
            {
                return "Password must not contain your username.";
            }
            if (CommonPasswords.Contains(password))
            {
                return "That password is too common. Please choose a harder one.";
            }
            return null;
        }

        public static string? ValidateAdminCode(string code)
        {
            if (code.Length < 8 || code.Length > 64 || code.Any(char.IsWhiteSpace))
            {
                return "Admin Access Code must be 8-64 characters with no spaces.";
            }
            return null;
        }

        public static string? ValidateSecurityQA(string? question, string? answer)
        {
            if (string.IsNullOrEmpty(question) || Array.IndexOf(SecurityQuestions, question) < 0)
            {
                return "Please choose a security question.";
            }
            string normalized = NormalizeAnswer(answer);
            if (normalized.Length < 3 || normalized.Length > 100)
            {
                return "Security answer must be between 3 and 100 characters.";
            }
            return null;
        }

        public static string? ValidateHolder(string input, out string clean)
        {
            clean = NormalizeName(input);
            if (clean.Length == 0)
            {
                return "Please enter a name.";
            }
            if (clean.Length < 2 || clean.Length > 100)
            {
                return "Name must be between 2 and 100 characters.";
            }
            if (!Regex.IsMatch(clean, @"^[\p{L}\p{N} .,'\-]+$") || !Regex.IsMatch(clean, @"\p{L}"))
            {
                return "Name may only contain letters, numbers, spaces and . , ' -  (and must contain at least one letter).";
            }
            return null;
        }

        public static string? ValidateAssetText(string input, string label, int maxLength, out string clean)
        {
            clean = NormalizeName(input);
            if (clean.Length == 0)
            {
                return $"Please enter the {label}.";
            }
            if (clean.Length > maxLength)
            {
                return $"{label} must be {maxLength} characters or fewer.";
            }
            if (clean.Any(char.IsControl))
            {
                return $"{label} contains invalid characters.";
            }
            return null;
        }

        public static string? ValidateCost(string input, out decimal cost)
        {
            cost = 0;
            if (!decimal.TryParse(input.Trim(), NumberStyles.Number | NumberStyles.AllowCurrencySymbol,
                    CultureInfo.CurrentCulture, out decimal parsed))
            {
                return "Cost must be a number (for example 52000 or 52,000.50).";
            }
            if (parsed <= 0)
            {
                return "Cost must be greater than zero.";
            }
            if (parsed > 999_999_999.99m)
            {
                return "Cost is too large (maximum is 999,999,999.99).";
            }
            if (decimal.Round(parsed, 2) != parsed)
            {
                return "Cost can have at most 2 decimal places.";
            }
            cost = parsed;
            return null;
        }
    }
}
