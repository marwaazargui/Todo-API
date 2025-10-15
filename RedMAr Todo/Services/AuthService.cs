using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using RedMAr_Todo.Models;
using RedMarCore.ViewModels;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using System.Text;
using RedMAr_Todo.Helpers;

using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace RedMAr_Todo.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly Jwt _jwt;

        public AuthService(UserManager<ApplicationUser> userManager, IOptions<Jwt> jwtOptions)
        {
            _userManager = userManager;
            _jwt = jwtOptions.Value;
            if (string.IsNullOrEmpty(_jwt.Key))
                throw new Exception("JWT Key configuration is missing or empty!");

        }

        public async Task<AuthModel> RegisterAsync(RegisterModel model)
        {
            // Check if email already exists
            if (await _userManager.FindByEmailAsync(model.Email) is not null)
            {
                return new AuthModel { IsAuthenticated = false, Message = "Email is already registered!" };
            }

            // Create user
            var user = new ApplicationUser
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                UserName = model.Email, // username same as email
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                IsActive = true,
                Enabled = true,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                string errors = string.Join(", ", result.Errors);
                return new AuthModel { IsAuthenticated = false, Message = errors };
            }

            // Assign role
            var roleResult = await _userManager.AddToRoleAsync(user, model.Role);
            if (!roleResult.Succeeded)
            {
                string errors = string.Join(", ", roleResult.Errors);
                return new AuthModel { IsAuthenticated = false, Message = errors };
            }

            return new AuthModel
            {
                IsAuthenticated = true,
                Message = "Registration successful",
                Email = user.Email,
                Username = user.UserName,
                Roles = new List<string> { model.Role }

            };
        }

        public async Task<AuthModel> GetTokenAsync(TokenRequestModel model)
        {
            var authModel = new AuthModel();
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is null || !await _userManager.CheckPasswordAsync(user, model.Password))
            {
                authModel.Message = "Email or password is incorrect";
                return authModel;
            }

            // Optional checks
            if (!user.EmailConfirmed)
            {
                authModel.Message = "Email not confirmed.";
                return authModel;
            }

            // Create JWT
            var jwtSecurityToken = await CreateJwtToken(user);
            var rolesList = await _userManager.GetRolesAsync(user);

            authModel.Succeeded = true;
            authModel.IsAuthenticated = true;
            authModel.Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
            authModel.Email = user.Email;
            authModel.Username = user.UserName;
            authModel.ExpiresOn = jwtSecurityToken.ValidTo;
            authModel.Roles = rolesList.ToList();

            return authModel;
        }

        private async Task<JwtSecurityToken> CreateJwtToken(ApplicationUser user)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);

            var roleClaims = roles.Select(r => new Claim("roles", r)).ToList();

            var claims = new[]
            {
        new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim(JwtRegisteredClaimNames.Email, user.Email),
        new Claim("uid", user.Id)
    }
            .Union(userClaims)
            .Union(roleClaims);

            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(_jwt.DurationInDays),
                signingCredentials: signingCredentials);

            return jwtSecurityToken;
        }
        public async Task<IdentityResult> ChangePassword(RedMarCore.ViewModels.ChangePassword model, string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
            return result;
        }


    }
}