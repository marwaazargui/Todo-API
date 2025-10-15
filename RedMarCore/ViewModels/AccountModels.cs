using System.ComponentModel.DataAnnotations;

namespace RedMarCore.ViewModels
{
    public class RegisterModel
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        [Display(Name = "Email")]
        [StringLength(250, ErrorMessage = "The {0} is too long")]
        public string Email { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        [StringLength(250, ErrorMessage = "The {0} is too long")]
        public string ConfirmPassword { get; set; }
        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(250, ErrorMessage = "The {0} is too long")]
        [Display(Name = "FirstName")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(250, ErrorMessage = "The {0} is too long")]
        [Display(Name = "LastName")]
        public string LastName { get; set; }


        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(20, ErrorMessage = "The {0} is too long")]
        [Display(Name = "PhoneNumber")]
        public string PhoneNumber { get; set; }  // ✅ Added

        public string Role { get; set; }
        public bool IsActive { get; set; } = false;
    }

    public class TokenRequestModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
    public class AuthModel
    {
        public string? Message { get; set; }
        public bool IsAuthenticated { get; set; } = false;
        public string? Username { get; set; }
        public string? Email { get; set; }
        public List<string>? Roles { get; set; }
        public string? Token { get; set; }
        public DateTime? ExpiresOn { get; set; }
        public string? Code { get; set; }
        public string Name { get; set; }
        public bool Succeeded { get; set; }
        public string UserId { get; set; }
    }


    public class ProfileViewModel
    {
        [Required(ErrorMessage = "The {0} is required field")]
        [Display(Name = "FirstName")]
        [StringLength(250, ErrorMessage = "The {0} is too long")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "The {0} is required field")]
        [Display(Name = "LastName")]
        [StringLength(250, ErrorMessage = "The {0} is too long")]
        public string LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string Email { get; set; }


    }

    public class ChangePassword
    {
        [Required(ErrorMessage = "The {0} is required field")]

        [DataType(DataType.Password)]
        [Display(Name = "Current password")]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "The {0} is required field")]

        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "New password")]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm new password")]
        [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }

}