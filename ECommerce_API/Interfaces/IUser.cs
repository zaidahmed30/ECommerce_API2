using ECommerce_API.DTOs.User;

namespace ECommerce_API.Interfaces
{
    public interface IUser
    {
        Task<IEnumerable<UserResponseDTO>> GetAllUsers();
        Task<UserResponseDTO?> GetUserById(long id);
        Task<long> CreateUser(CreateUserDTO user);
        Task<bool> UpdateUser(long id, UpdateUserDTO user);
        Task<bool> DeleteUser(long id);
    }
}
