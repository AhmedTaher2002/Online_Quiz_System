using Microsoft.AspNetCore.Identity;

namespace ExaminationSystem.Helper
{
    public interface IPasswordService
    {
        string Hash(string password);

        bool Verify(string storedHash, string password);
    }

    /// <summary>
    /// Password hashing for the account entities, using the ASP.NET Core Identity
    /// PBKDF2 implementation (versioned format, salted per password).
    /// </summary>
    public class PasswordService : IPasswordService
    {
        private readonly PasswordHasher<object> _hasher = new();

        public string Hash(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("A password is required.", nameof(password));
            }

            return _hasher.HashPassword(new object(), password);
        }

        public bool Verify(string storedHash, string password)
        {
            if (string.IsNullOrWhiteSpace(storedHash) || string.IsNullOrEmpty(password))
            {
                return false;
            }

            try
            {
                var result = _hasher.VerifyHashedPassword(new object(), storedHash, password);
                return result != PasswordVerificationResult.Failed;
            }
            catch (FormatException)
            {
                // The stored value is not a hash, which means the account predates hashing.
                return false;
            }
        }
    }
}
