using System.ComponentModel.DataAnnotations;

namespace ECommerce_API.DTOs.User
{
    public class UpdateUserDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string FullName { get; set; } = string.Empty;
    }
}
