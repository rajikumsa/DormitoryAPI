using Dormitory.Domain.Interfaces;
using Dormitory.Domain.Models;
using DormitoryAPI.DTOs.Account;
using DormitoryAPI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Dormitory.Infrastructure.Identity
{
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IConfiguration _configuration;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ITokenService _tokenService;

        public IdentityService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IConfiguration configuration, RoleManager<IdentityRole> roleManager, ITokenService tokenService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
            _roleManager = roleManager;
            _tokenService = tokenService;
        }




        public async Task<string?> RegisterAsync(Register registerModel)
        {
            var user = new AppUser
            {
                UserName = registerModel.Username,
                Email = registerModel.Email
            };

            var result = await _userManager.CreateAsync(user, registerModel.Password);

            if (result.Succeeded)
            {
                return user.Id; // This will give you the userId
            }

            return null;
        }



        public async Task<string?> LoginAsync(string username, string password, bool rememberMe)
        {
            var result = await _signInManager.PasswordSignInAsync(username, password, rememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                var user = await _userManager.FindByNameAsync(username);
                return user?.Id;  // This should return the user ID
            }

            return null;
        }



        public async Task<string> GenerateTokenAsync(Login loginModel)
{
    var user = await _userManager.FindByNameAsync(loginModel.Username);
    if (user == null)
        return null;

    return _tokenService.CreateToken(user); // Use TokenService to generate token
}



        public async Task<string> GetUserIdByUsernameAsync(string username)
        {
            var user = await _userManager.FindByNameAsync(username);
            return user?.Id;
        }

        public async Task<IdentityResult> ConfirmEmailAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            return await _userManager.ConfirmEmailAsync(user, token);
        }


        public async Task<string> GeneratePasswordResetTokenAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            return await _userManager.GeneratePasswordResetTokenAsync(user);
        }

        public async Task<IdentityResult> ResetPasswordAsync(string email, string token, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(email);
            return await _userManager.ResetPasswordAsync(user, token, newPassword);
        }


        public async Task<IdentityResult> EnableTwoFactorAuthenticationAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            user.TwoFactorEnabled = true;
            return await _userManager.UpdateAsync(user);
        }


      

        public async Task<IdentityResult> AssignRoleToUserAsync(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            return await _userManager.AddToRoleAsync(user, roleName);
        }

        public async Task<IdentityResult> RemoveRoleFromUserAsync(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            return await _userManager.RemoveFromRoleAsync(user, roleName);
        }

        public async Task<IList<string>> GetUserRolesAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                throw new Exception("User not found"); // Handle this error appropriately
            }

            var roles = await _userManager.GetRolesAsync(user);
            return roles;
        }



        public async Task<LoginResponse?> RefreshTokenAsync(string refreshToken)
        {
            // Validate the refresh token and generate a new JWT
            // You will need a way to validate the refresh token here
            // Example assumes you have a method to validate and retrieve user by refresh token

            var user = await GetUserByRefreshTokenAsync(refreshToken); // Implement this method
            if (user == null)
                return null;

            var newToken = GenerateToken(user); // Implement token generation
            return new LoginResponse { Token = newToken };
        }

        private string GenerateToken(AppUser user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(ClaimTypes.NameIdentifier, user.Id)
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha512Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private Task<AppUser> GetUserByRefreshTokenAsync(string refreshToken)
        {
            // Implement token validation and retrieval of user
            throw new NotImplementedException();
        }


        public async Task<UserInfoResponse?> GetUserInfoAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return null;

            return new UserInfoResponse
            {
                UserName = user.UserName,
                Email = user.Email,
                // Add more user properties as needed
            };
        }


        public async Task<IList<string>> GetAdminInfoAsync()
        {
            var adminRole = await _roleManager.FindByNameAsync("Admin");
            if (adminRole == null)
            {
                return new List<string>();
            }

            var usersInRole = await _userManager.GetUsersInRoleAsync(adminRole.Name);
            return usersInRole.Select(u => u.UserName).ToList();
        }

        public async Task<IList<string>> GetManagerInfoAsync()
        {
            var managerRole = await _roleManager.FindByNameAsync("Manager");
            if (managerRole == null)
            {
                return new List<string>();
            }

            var usersInRole = await _userManager.GetUsersInRoleAsync(managerRole.Name);
            return usersInRole.Select(u => u.UserName).ToList();
        }

        public async Task<IList<string>> GetAdminOrManagerInfoAsync()
        {
            var admins = await GetAdminInfoAsync();
            var managers = await GetManagerInfoAsync();
            return admins.Concat(managers).ToList();
        }


        public async Task<AppUser?> Authenticate(string username, string password)
        {
            var user = await _userManager.FindByNameAsync(username);
            if (user != null && await _userManager.CheckPasswordAsync(user, password))
            {
                return user;
            }
            return null;
        }

        public async Task<bool> Authorize(AppUser user, string action)
        {
            // Implement authorization logic, possibly checking user roles or permissions
            // Example:
            var roles = await _userManager.GetRolesAsync(user);
            // Check if user has the required role for the action
            return roles.Contains(action);
        }

        public async Task<bool> IsAdminAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;
            return await _userManager.IsInRoleAsync(user, "Admin");
        }

        public async Task<bool> IsManagerAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;
            return await _userManager.IsInRoleAsync(user, "Manager");
        }

        public async Task<bool> IsAdminOrManagerAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;
            var roles = await _userManager.GetRolesAsync(user);
            return roles.Contains("Admin") || roles.Contains("Manager");
        }

        public async Task<Result> UpdateUserInfoAsync(string userName, string email, string phoneNumber)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user == null)
            {
                return Result.Failure("User not found.");
            }

            user.Email = email;
            user.PhoneNumber = phoneNumber;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded ? Result.Success() : Result.Failure("Failed to update user information.");
        }
        // Other methods...
    }
}
