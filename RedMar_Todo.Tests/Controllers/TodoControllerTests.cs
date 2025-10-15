using Xunit;
using RedMar_Todo.Tests.Helpers;
using RedMAr_Todo.Controllers;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using RedMarCore.Models.RedMarCore.Models;

namespace RedMar_Todo.Tests
{
    public class TodoControllerTests
    {

        [Fact]
        public async Task Create_WhenValid_ReturnsOk()
        {
            // Arrange
            var controller = TodoControllerTestsHelper.GetControllerWithInMemoryDb();
            var newTaskDto = new RedMarCore.Models.TaskCreateDto
            {
                Name = "Test Task",
                Description = "This is a test task"
            };

            // Act
            var actionResult = await controller.Create(newTaskDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnedTask = Assert.IsType<RedMarCore.Models.TaskResponseDto>(okResult.Value);

            Assert.Equal("Test Task", returnedTask.Name);
            Assert.Equal("This is a test task", returnedTask.Description);
            Assert.Equal("Pending", returnedTask.Status); // Default status
        }
        [Fact]
        public async Task Update_WhenValid_ReturnsOk()
        {
            // Arrange
            var controller = TodoControllerTestsHelper.GetControllerWithInMemoryDb(out var context);

            var task = new RedMarCore.Models.Task
            {
                Name = "Original",
                Description = "Old description",
                UserId = "user1",
                Status = "Pending", // required!
                Enabled = true      // also required if not nullable
            };
            context.Tasks.Add(task);
            context.SaveChanges();

            var dbTask = context.Tasks.FirstOrDefault();
            Console.WriteLine($"Task Id={dbTask.Id}, UserId={dbTask.UserId}, Enabled={dbTask.Enabled}");
            var updateDto = new TaskDto
            {
                Name = "Updated Task",
                Description = "Updated description"
            };

            // Act
            var result = await controller.Update(task.Id, updateDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var message = okResult.Value as dynamic;
            Assert.Equal("Task has been updated successfully", message.Message);
            var updatedTask = context.Tasks.First();
            Assert.Equal("Updated Task", updatedTask.Name);
            Assert.Equal("Updated description", updatedTask.Description);
        }

    }
}
