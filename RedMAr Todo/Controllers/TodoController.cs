using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PagedList;
using RedMarCore.Data;
using RedMarCore.Models;
using System.Security.Claims;
using RedMarCore.Models;
using RedMAr_Todo.Controllers;
using RedMarCore.Models.RedMarCore.Models;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using System.Threading.Tasks;

namespace RedMar_Todo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TodoController : BaseController
    {
        private readonly RtodoContext _context;

        public TodoController(RtodoContext context)
        {
            _context = context;
        }

        // GET: api/Todo
        [HttpGet]
        [Authorize]
        public IActionResult GetAll(
            int? pageNumber = 1,
            int? pageSize = 10,
            string? search = "",
            string? sortField = "Id",
            string? sortOrder = "desc",
            string? status = null)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var tasks = _context.Tasks
                .Where(t => t.UserId == userId && t.Enabled)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                tasks = tasks.Where(t => (t.Name != null && t.Name.ToLower().Contains(search)) ||
                                         (t.Description != null && t.Description.ToLower().Contains(search)));
            }

            if (!string.IsNullOrWhiteSpace(sortField))
            {
                tasks = sortOrder == "asc"
                    ? tasks.OrderBy(e => EF.Property<object>(e, sortField))
                    : tasks.OrderByDescending(e => EF.Property<object>(e, sortField));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                status = status.ToLower();
                tasks = tasks.Where(t => t.Status.ToLower().Contains(status));
            }

            var viewModel = tasks.Select(t => new
            {
                t.Id,
                t.Name,
                t.Description,
                t.Status
            });

            var pagedList = viewModel.ToPagedList(pageNumber ?? 1, pageSize ?? 10);

            return Ok(new
            {
                Tasks = pagedList,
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

        // GET: api/Todo/5
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskDto>> GetById(int id)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var task = await _context.Tasks
                .Where(t => t.Id == id && t.UserId == userId)
                .Select(t => new TaskDto
                {
                    Name = t.Name,
                    Description = t.Description,
                })
                .FirstOrDefaultAsync();

            if (task == null) return NotFound();

            return Ok(task);
        }



        // POST: api/Todo
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<RedMarCore.Models.Task>> Create(TaskCreateDto dto)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var task = new RedMarCore.Models.Task
            {
                Name = dto.Name,
                Description = dto.Description,
                UserId = userId,
                Status = "Pending" // <-- explicitly set default for tests

            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();


            return Ok(new TaskResponseDto
            {
                Id = task.Id,
                Name = task.Name,
                Description = task.Description,
                Status = task.Status
            });
        }



        // PUT: api/Todo/5
        [HttpPut("{id}")]
        [Authorize]

        public async Task<IActionResult> Update(int id, [FromBody] TaskDto updatedTask)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var existingTask = await _context.Tasks
                .Where(t => t.Id == id && t.UserId == userId)
                .FirstOrDefaultAsync();

            if (existingTask == null) return NotFound();

            existingTask.Name = updatedTask.Name;
            existingTask.Description = updatedTask.Description;

            await _context.SaveChangesAsync();

            return Ok(new MessageResponseDto { Message = "Task has been updated successfully" });
        }

        // DELETE: api/Todo/5
        [HttpDelete("{id}")]
        [Authorize]

        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var task = await _context.Tasks
                .Where(t => t.Id == id && t.UserId == userId)
                .FirstOrDefaultAsync();

            if (task == null) return NotFound();
            task.Enabled = false;
            await _context.SaveChangesAsync();

            return Ok(new {Message="Task has been deleted"});
        }

        // PUT: api/Todo/activate/5
        [HttpPut("activate/{id}")]
        [Authorize]

        public async Task<IActionResult> Activate(int id)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var task = await _context.Tasks
                .Where(t => t.Id == id && t.UserId == userId)
                .FirstOrDefaultAsync();

            if (task == null) return NotFound();

            if (task.Status == "Pending")
                task.Status = "In Progress";
            else if (task.Status == "In Progress")
                task.Status = "Completed";
            else
                return BadRequest("Task is already completed or in an unknown state.");

            await _context.SaveChangesAsync();


            return Ok(new { Message = $"Task status updated to {task.Status}" });
        }
    }
}
