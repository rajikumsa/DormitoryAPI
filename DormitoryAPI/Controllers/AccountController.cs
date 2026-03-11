using Dormitory.Domain.Interfaces;
using Dormitory.Domain.Models;
using DormitoryAPI.DTOs.Account;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace DormitoryAPI.Controllers
{
    [Route("api/account")]
    [ApiController]
    [Authorize]
    public class AccountController : ControllerBase
    {
        private readonly IIdentityService _identityService;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(IIdentityService identityService, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _identityService = identityService;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier); // Gets the user ID from the token claims
        }

        [AllowAnonymous]
        [HttpPost("register")]

        public async Task<IActionResult> Register([FromBody] Register registerModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = await _identityService.RegisterAsync(registerModel);

            if (userId != null)
            {
                var token = await _identityService.GenerateTokenAsync(new Login
                {
                    Username = registerModel.Username,
                    Password = registerModel.Password
                });

                return Ok(new NewUser
                {
                    UserName = registerModel.Username,
                    Email = registerModel.Email,
                    Token = token
                });
            }

            return BadRequest("Registration failed.");
        }


        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Login loginModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = await _identityService.LoginAsync(loginModel.Username, loginModel.Password, false);

            if (userId != null)
            {
                var token = await _identityService.GenerateTokenAsync(loginModel);
                if (string.IsNullOrEmpty(token))
                    return Unauthorized("Unable to generate token.");

                return Ok(new NewUser
                {
                    UserName = loginModel.Username,
                    Token = token,
                    UserId = userId  // Include the userId in the response
                });
            }

            return Unauthorized("Invalid username or password.");
        }




        [HttpPost("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] string userId, [FromQuery] string token)
        {
            var result = await _identityService.ConfirmEmailAsync(userId, token);

            if (result.Succeeded)
                return Ok("Email confirmed successfully!");

            return BadRequest(result.Errors);
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] PasswordResetRequest request)
        {
            var token = await _identityService.GeneratePasswordResetTokenAsync(request.Email);

            if (string.IsNullOrEmpty(token))
                return BadRequest("Unable to generate password reset token.");

            return Ok(new { Token = token });
        }




        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] PasswordResetRequest request, [FromQuery] string token, [FromQuery] string newPassword)
        {
            var result = await _identityService.ResetPasswordAsync(request.Email, token, newPassword);

            if (result.Succeeded)
                return Ok("Password reset successfully!");

            return BadRequest(result.Errors);
        }



        [HttpPost("enable-2fa")]
        public async Task<IActionResult> EnableTwoFactorAuthentication([FromQuery] string userId)
        {
            var result = await _identityService.EnableTwoFactorAuthenticationAsync(userId);

            if (result.Succeeded)
                return Ok("Two-factor authentication enabled.");

            return BadRequest(result.Errors);
        }


        [Authorize(Roles = "Admin")]
        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRoleToUser([FromBody] AssignRoleRequest request)
        {
            var user = await _userManager.FindByIdAsync(request.UserId);
            if (user == null) return NotFound("User not found");

            if (!await _roleManager.RoleExistsAsync(request.RoleName))
                return BadRequest("Role does not exist");

            var result = await _userManager.AddToRoleAsync(user, request.RoleName);
            if (result.Succeeded) return Ok("Role assigned");

            return BadRequest(result.Errors);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("remove-role")]
        public async Task<IActionResult> RemoveRoleFromUser([FromQuery] string userId, [FromQuery] string roleName)
        {
            var result = await _identityService.RemoveRoleFromUserAsync(userId, roleName);

            if (result.Succeeded)
                return Ok("Role removed from user.");

            return BadRequest(result.Errors);
        }

     

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] string refreshToken)
        {
            var response = await _identityService.RefreshTokenAsync(refreshToken);

            if (response != null)
                return Ok(response);

            return Unauthorized("Invalid refresh token.");
        }



        [HttpPost("authenticate")]
        public async Task<IActionResult> Authenticate([FromBody] Login login)
        {
            var user = await _identityService.Authenticate(login.Username, login.Password);
            if (user == null)
            {
                return Unauthorized("Invalid username or password.");
            }

            return Ok(user);
        }



        [HttpPost("authorize")]
        public async Task<IActionResult> Authorize([FromBody] Authorize authorize)
        {
            var user = await _identityService.Authenticate(authorize.Username, authorize.Password);
            if (user == null)
            {
                return Unauthorized("Invalid username or password.");
            }

            var isAuthorized = await _identityService.Authorize(user, authorize.Action);
            return Ok(isAuthorized);
        }


        [HttpGet("user-roles/{userId}")]
        public async Task<IActionResult> GetUserRoles(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound("User not found");
            }

            var roles = await _userManager.GetRolesAsync(user);
            return Ok(roles);
        }



        [HttpGet("admins")]
        public async Task<IActionResult> GetAdminInfoAsync()
        {
            var admins = await _identityService.GetAdminInfoAsync();
            return Ok(admins);
        }



        [Authorize(Roles = "Admin,Manager")]
        [HttpGet("managers")]
        public async Task<IActionResult> GetManagerInfoAsync()
        {
            var managers = await _identityService.GetManagerInfoAsync();
            return Ok(managers);
        }


        [Authorize(Roles = "Admin,Manager")]
        [HttpGet("admin-or-managers")]
        public async Task<IActionResult> GetAdminOrManagerInfoAsync()
        {
            var users = await _identityService.GetAdminOrManagerInfoAsync();
            return Ok(users);
        }



        [HttpGet("check-admin")]
        public async Task<IActionResult> CheckAdmin()
        {
            var userId = GetUserId(); // Get the current user's ID
            var isAdmin = await _identityService.IsAdminAsync(userId);

            return Ok(isAdmin);
        }

        [HttpGet("isAdmin/{userId}")]
        public async Task<IActionResult> IsAdmin(string userId)
        {
            var result = await _identityService.IsAdminAsync(userId);
            return Ok(result);
        }

        [HttpGet("isManager/{userId}")]
        public async Task<IActionResult> IsManager(string userId)
        {
            var result = await _identityService.IsManagerAsync(userId);
            return Ok(result);
        }

        [HttpGet("isAdminOrManager/{userId}")]
        public async Task<IActionResult> IsAdminOrManager(string userId)
        {
            var result = await _identityService.IsAdminOrManagerAsync(userId);
            return Ok(result);
        }

        [HttpPut("updateUserInfo")]
        public async Task<IActionResult> UpdateUserInfo([FromBody] UpdateUserInfo updateUserInfo)
        {
            var userId = GetUserId(); // Get the current user's ID
            var result = await _identityService.UpdateUserInfoAsync(
                updateUserInfo.UserName,
                updateUserInfo.Email,
                updateUserInfo.PhoneNumber);

            return result.IsSuccess ? Ok() : BadRequest(result.Message);
        }
    }
}
