using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoodSangalo.Services
{
    public interface ISecurityService
    {
        Task<bool> HasPasswordAsync();
        Task<bool> SetPasswordAsync(string password);
        Task<bool> VerifyPasswordAsync(string password);
        Task<bool> ChangePasswordAsync(string oldPassword, string newPassword);
        bool IsAuthenticated { get; }
        void SetAuthenticated(bool value);
    }
}
