using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RedMarCore.Data;
using RedMarCore.Models;
using RedMar_Todo.Controllers;
using System;
using System.Security.Claims;

namespace RedMar_Todo.Tests.Helpers
{
    public static class TodoControllerTestsHelper
    {
        // Existing method
        public static TodoController GetControllerWithInMemoryDb()
        {
            var options = new DbContextOptionsBuilder<RtodoContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var context = new RtodoContext(options);

            // Seed user
            context.AspNetUsers.Add(new AspNetUser { Id = "user1", UserName = "testuser" });
            context.SaveChanges();

            var controller = new TodoController(context);

            // Mock HttpContext with a user
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(
                        new ClaimsIdentity(new Claim[] { new Claim(ClaimTypes.NameIdentifier, "user1") })
                    )
                }
            };

            return controller;
        }

        // New overload with out context
        public static TodoController GetControllerWithInMemoryDb(out RtodoContext context)
        {
            var options = new DbContextOptionsBuilder<RtodoContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            context = new RtodoContext(options);

            // Seed user
            context.AspNetUsers.Add(new AspNetUser { Id = "user1", UserName = "testuser" });
            context.SaveChanges();

            var controller = new TodoController(context);

            // Mock HttpContext with a user
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(
              new ClaimsIdentity(new Claim[]
              {
                new Claim("uid", "user1") // <-- matches GetUserId()
              }, "TestAuth") // optional auth type
          )
                }
            };

            return controller;
        }
    }
}
