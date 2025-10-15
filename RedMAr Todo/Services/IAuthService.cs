using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using RedMarCore.ViewModels; // ✅ important

namespace RedMAr_Todo.Services
{
    public interface IAuthService
    {
        Task<AuthModel> RegisterAsync(RegisterModel model);
        Task<AuthModel> GetTokenAsync(TokenRequestModel model);
        Task<IdentityResult> ChangePassword(RedMarCore.ViewModels.ChangePassword model, string userId);

    }
}
