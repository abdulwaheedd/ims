using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace IMS.Data
{
    public class PMSUser: IdentityUser
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string EmployeeId { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string UserRole { get; set; } = string.Empty;
        public string? PhotoPath { get; set; } = string.Empty;
    }
}
