using System.Security.Cryptography;
using System.Text;

namespace MoodSangalo.Services
{
    public class SecurityService : ISecurityService
    {
        private const string PasswordKey = "app_password_hash";
        private bool isAuthenticated = false;

        public bool IsAuthenticated => isAuthenticated;

        public void SetAuthenticated(bool value)
        {
            isAuthenticated = value;
        }

        public Task<bool> HasPasswordAsync()
        {
            var hash = Preferences.Get(PasswordKey, string.Empty);
            return Task.FromResult(!string.IsNullOrEmpty(hash));
        }

        public Task<bool> SetPasswordAsync(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return Task.FromResult(false);

            var hash = HashPassword(password);
            Preferences.Set(PasswordKey, hash);
            isAuthenticated = true;
            return Task.FromResult(true);
        }

        public Task<bool> VerifyPasswordAsync(string password)
        {
            var storedHash = Preferences.Get(PasswordKey, string.Empty);
            if (string.IsNullOrEmpty(storedHash))
                return Task.FromResult(false);

            var inputHash = HashPassword(password);
            var isValid = storedHash == inputHash;

            if (isValid)
                isAuthenticated = true;

            return Task.FromResult(isValid);
        }

        public async Task<bool> ChangePasswordAsync(string oldPassword, string newPassword)
        {
            if (!await VerifyPasswordAsync(oldPassword))
                return false;

            return await SetPasswordAsync(newPassword);
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}