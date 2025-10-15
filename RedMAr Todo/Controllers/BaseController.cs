using Microsoft.AspNetCore.Mvc;
using RedMarCore.Data;

namespace RedMAr_Todo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {
        protected string GetUserId()
        {
            return User.Claims?.FirstOrDefault(c => c.Type == "uid")?.Value ?? "";
        }
       
	}
}