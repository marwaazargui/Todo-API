using Microsoft.AspNetCore.Mvc;
using RedMarCore.ViewModels;
using RedMAr_Todo.Services;
using RedMarCore.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace RedMAr_Todo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : BaseController
    {
        private readonly IAuthService _authService;
        private readonly RtodoContext _db;
        private readonly IConfiguration _configuration;

        // Constructor with full body and proper assignments
        public AccountController(RtodoContext db, IAuthService authService, IConfiguration configuration)
        {
            _db = db;
            _authService = authService;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            var result = await _authService.RegisterAsync(model);
            if (!result.IsAuthenticated)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(TokenRequestModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                var result = await _authService.GetTokenAsync(model);
                if (!result.Succeeded)
                    return BadRequest(new { result.Message });

                if (!result.IsAuthenticated)
                    return BadRequest(result);

                var user = _db.AspNetUsers.FirstOrDefault(u => u.UserName == result.Username);
                if (user == null)
                    return BadRequest(new { Message = "Login or password is incorrect" });

                var roles = user.Roles.Select(r => r.NormalizedName).ToList();

                return Ok(new
                {
                    result.Message,
                    result.Token,
                    result.Email,
                    result.IsAuthenticated,
                    result.Username,
                    result.ExpiresOn,
                    user.ProfilePicture,
                    user.FirstName,
                    user.LastName,
                    roles
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [Authorize]
        [HttpGet]
        [Route("Profile")]
        public IActionResult Profile()
        {
            var userId = GetUserId();
            var user = _db.AspNetUsers.Find(userId);
            if (user == null) return BadRequest(new { Message = "User not found" });
            try
            {
                var role = user.Roles.FirstOrDefault();
                var profile = new
                {
                    user.ProfilePicture,
                    user.FirstName,
                    user.LastName,
                    user.Email,
                    user.PhoneNumber,
                };

                return Ok(new
                {
                    Profile = profile,
                    //IsManager = string.IsNullOrEmpty(user.ManagerId)
                });
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }
        [Authorize]
        [HttpPut]
        [Route("EditProfile")]
        public IActionResult EditProfile(ProfileViewModel model)
        {
            try
            {
                var userId = GetUserId();
                var user = _db.AspNetUsers
                              .Include(u => u.Roles) // Make sure roles are loaded
                              .FirstOrDefault(u => u.Id == userId);

                if (user == null)
                {
                    return BadRequest(new { Message = "User not found" });
                }

                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.PhoneNumber = model.PhoneNumber;
                user.Email = model.Email;

                _db.SaveChanges();
                return Ok();
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("ChangePassword")]
        public async Task<ActionResult> ChangePassword(RedMarCore.ViewModels.ChangePassword model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = GetUserId();
            if (userId == null) return StatusCode(401, new { Message = "Not authorized" });

            var result = await _authService.ChangePassword(model, userId);

            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok();
        }
    }


}
