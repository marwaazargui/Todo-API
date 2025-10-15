using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using RedMarCore.Models;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using RedMAr_Todo.Controllers;
using RedMAr_Todo.Models;
using Microsoft.Build.Framework;
using Microsoft.EntityFrameworkCore;
using PagedList;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Only authenticated users
public class UsersController : BaseController
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UsersController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    // GET: api/Users
    [HttpGet]
    public async Task<IActionResult> GetAllUsers(
        int? pageNumber = 1,
            int? pageSize = 10,
            string? search = "",
            string? sortField = "Id",
            string? sortOrder = "desc",
            string? status = null)

    {
        // Get current user ID from token
        var userId = GetUserId();
        if (string.IsNullOrEmpty(userId))
            return Unauthorized("Invalid token");

        var currentUser = await _userManager.FindByIdAsync(userId);
        if (currentUser == null)
            return NotFound("User not found");

        // Optional: check if the current user is an admin
        var currentUserRoles = await _userManager.GetRolesAsync(currentUser);
        if (!currentUserRoles.Contains("Admin"))
            return Forbid("You do not have permission to view users");

        // Get all users and their roles
        var users = _userManager.Users.Where(u=>u.Enabled).AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            search = search.ToLower();
            users = users.Where(t => (t.FirstName != null && t.FirstName.ToLower().Contains(search)) ||
                                     (t.LastName != null && t.LastName.ToLower().Contains(search)));
        }

        if (!string.IsNullOrWhiteSpace(sortField))
        {
            users = sortOrder == "asc"
                ? users.OrderBy(e => EF.Property<object>(e, sortField))
                : users.OrderByDescending(e => EF.Property<object>(e, sortField));
        }

        var viewModel = users.Select(u => new
        {
            u.Id,
            u.FirstName,
            u.LastName,
            u.Email,
            u.IsActive,
            u.Created,
        }).ToList();


        // Add roles for each user
        var userViewModel = new List<object>();
        foreach (var user in viewModel)
        {
            var appUser = await _userManager.FindByIdAsync(user.Id);
            var roles = await _userManager.GetRolesAsync(appUser);

            userViewModel.Add(new
            {
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                user.IsActive,
                Roles = roles,
                user.Created,
            });
        }

        // Apply pagination
        var pagedList = userViewModel.ToPagedList(pageNumber ?? 1, pageSize ?? 10);

        return Ok(new
        {
            Users = pagedList,
            Pagination = new
            {
                pagedList.PageCount,
                pagedList.PageNumber,
                pagedList.PageSize,
                pagedList.TotalItemCount,
                pagedList.HasPreviousPage,
                pagedList.HasNextPage,
                pagedList.IsFirstPage,
                pagedList.IsLastPage
            }
        });


    }
    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> ActivateUser(string id) // use string for IdentityUser key
    {
        // Get current user ID from token
        var userId = GetUserId();
        if (string.IsNullOrEmpty(userId))
            return Unauthorized("Invalid token");

        var currentUser = await _userManager.FindByIdAsync(userId);
        if (currentUser == null)
            return NotFound("User not found");

        // Optional: check if the current user is an admin
        var currentUserRoles = await _userManager.GetRolesAsync(currentUser);
        if (!currentUserRoles.Contains("Admin"))
            return Forbid("You do not have permission to activate users");

        var existingUser = await _userManager.FindByIdAsync(id);
        if (existingUser == null) return NotFound("User not found");

        existingUser.IsActive = true;
        await _userManager.UpdateAsync(existingUser);

        return Ok(new { message = "User activated successfully" });
    }




}
