using Dormitory.Domain.Models;
using DormitoryAPI.DTOs.Account;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dormitory.Domain.Interfaces
{
    public interface IIdentityService
    {

        Task<string?> RegisterAsync(Register registerModel);
        Task<string?> LoginAsync(string username, string password, bool rememberMe);
        Task<string> GenerateTokenAsync(Login loginModel); // Token generation method
        Task<IdentityResult> ConfirmEmailAsync(string userId, string token);
        Task<string> GeneratePasswordResetTokenAsync(string email);
        Task<IdentityResult> ResetPasswordAsync(string email, string token, string newPassword);
        Task<IdentityResult> EnableTwoFactorAuthenticationAsync(string userId);
        Task<IdentityResult> AssignRoleToUserAsync(string userId, string roleName);
        Task<IdentityResult> RemoveRoleFromUserAsync(string userId, string roleName);
        Task<IList<string>> GetUserRolesAsync(string userId);
        Task<LoginResponse?> RefreshTokenAsync(string refreshToken);
        Task<UserInfoResponse?> GetUserInfoAsync(string userId);

        Task<IList<string>> GetAdminInfoAsync();
        Task<IList<string>> GetManagerInfoAsync();
        Task<IList<string>> GetAdminOrManagerInfoAsync();

        Task<AppUser?> Authenticate(string username, string password);
        Task<bool> Authorize(AppUser user, string action);
        Task<bool> IsAdminAsync(string userId);
        Task<bool> IsManagerAsync(string userId);
        Task<bool> IsAdminOrManagerAsync(string userId);
        Task<Result> UpdateUserInfoAsync(string userName, string email, string phoneNumber);
    }
}
