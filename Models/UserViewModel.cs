using System.ComponentModel.DataAnnotations;

namespace IMS.Models
{
    public class UserViewModel
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;
        public string UserId { get; set; }
        [Display(Name = "Employee ID")]
        public string EmployeeId { get; set; }
        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string NormalizedUserName { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty;
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public string Email { get; set; }
        public string NormalizedEmail { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "Password and Confirmation Password do not match.")]
        public string ConfirmPassword { get; set; }
        public string? PhotoPath { get; set; }
        [Display(Name = "Profile Picture")]
        public IFormFile? ProfilePic { get; set; }
    }
}
