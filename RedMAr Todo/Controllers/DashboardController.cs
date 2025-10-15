using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RedMAr_Todo.Models;
using RedMarCore.Data;

namespace RedMAr_Todo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : BaseController
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RtodoContext _context;

        public DashboardController(UserManager<ApplicationUser> userManager, RtodoContext context)
        {
            _userManager = userManager;
            _context = context;
        }
        [Authorize]
        [HttpGet("Statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("Invalid token");

            var currentUser = await _userManager.FindByIdAsync(userId);
            if (currentUser == null)
                return NotFound("User not found");

            // Count of all tasks for this user
            var allTasksCount = _context.Tasks.Count(t => t.UserId == userId && t.Enabled);

            // Count of completed tasks for this user
            var completedTasksCount = _context.Tasks.Count(t => t.UserId == userId && t.Status == "Completed" && t.Enabled);

            // Count of active users
            var activeUsersCount = _userManager.Users.Count(u => u.Enabled && u.IsActive); // assuming you added Enabled column to users

            return Ok(new
            {
                AllTasks = allTasksCount,
                CompletedTasks = completedTasksCount,
                ActiveUsers = activeUsersCount
            });
        }

        [Authorize]
        [HttpGet("MonthlyTasks")]
        public async Task<IActionResult> GetMonthlyTasks()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("Invalid token");

            var currentUser = await _userManager.FindByIdAsync(userId);
            if (currentUser == null)
                return NotFound("User not found");

            // Get all tasks for this user
            var tasks = _context.Tasks
                .Where(t => t.UserId == userId && t.Enabled)
                .ToList();

            // Group by year, month, day
            var dailyStats = tasks
                .GroupBy(t => new { t.Created.Year, t.Created.Month, t.Created.Day })
                .Select(g =>
                {
                    var date = new DateTime(g.Key.Year, g.Key.Month, g.Key.Day);
                    var completed = g.Count(t => t.Status == "Completed");
                    var notCompleted = g.Count(t => t.Status != "Completed"); // Pending + In Progress etc.
                    return new
                    {
                        day = g.Key.Day,
                        completed,
                        notCompleted,
                        label = date.ToString("ddd dd"), // e.g., "Wed 20"
                        month = g.Key.Month,
                        year = g.Key.Year
                    };
                })
                .OrderBy(x => x.year)
                .ThenBy(x => x.month)
                .ThenBy(x => x.day)
                .ToList();
            return Ok(new
            {
                dailyStats,
            });
        }

        [Authorize]
        [HttpGet("MonthlyUsers")]
        public async Task<IActionResult> GetMonthlyUsers()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("Invalid token");

            var currentUser = await _userManager.FindByIdAsync(userId);
            if (currentUser == null)
                return NotFound("User not found");

            // Get all enabled users
            var users = _userManager.Users
                .Where(u => u.Enabled)
                .ToList();

            // Group by month
            var monthlyData = Enumerable.Range(1, 12) // Ensure all months exist
                .Select(month =>
                {
                    var count = users.Count(u => u.Created.Month == month && u.Created.Year == DateTime.UtcNow.Year);
                    return new
                    {
                        month = new DateTime(DateTime.UtcNow.Year, month, 1).ToString("MMM"), // "Jan", "Feb", etc.
                        users = count
                    };
                })
                .ToList();

            return Ok(monthlyData);
        }



    }
}
