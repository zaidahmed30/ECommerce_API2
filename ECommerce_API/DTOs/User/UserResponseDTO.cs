namespace ECommerce_API.DTOs.User
{
    public class UserResponseDTO
    {
        public long Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAtUtc { get; set; }
    }
}
