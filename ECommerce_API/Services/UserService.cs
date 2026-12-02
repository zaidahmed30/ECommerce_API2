using Dapper;
using ECommerce_API.Data;
using ECommerce_API.DTOs.User;
using ECommerce_API.Interfaces;
using ECommerce_API.Models;
using Microsoft.AspNetCore.Identity;

namespace ECommerce_API.Services
{
    public class UserService : IUser
    {
        private readonly DapperContext _context;
        private readonly PasswordHasher<User> _passwordHasher;

        public UserService(DapperContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
        }

        public async Task<long> CreateUser(CreateUserDTO user)
        {
            using var connection = _context.CreateConnection();
            var newUser = new User
            {
                Email = user.Email,
                FullName = user.FullName,
                Role = "Customer"
            };
            newUser.PasswordHash = _passwordHasher.HashPassword(
                newUser,
                user.Password
            );

            string query = @"
                INSERT INTO Users
                (
                    Email,
                    PasswordHash,
                    FullName,
                    Role,
                    CreatedAtUtc
                )
                OUTPUT INSERTED.Id
                VALUES
                (
                    @Email,
                    @PasswordHash,
                    @FullName,
                    @Role,
                    @CreatedAtUtc
                )";
            return await connection.QuerySingleAsync<long>(
                query,
                new
                {
                    newUser.Email,
                    newUser.PasswordHash,
                    newUser.FullName,
                    newUser.Role,
                    CreatedAtUtc = DateTime.UtcNow
                }
            );
        }

        public async Task<bool> DeleteUser(long id)
        {
            using var connection = _context.CreateConnection();
            string query = @"
                DELETE FROM Users
                WHERE Id = @Id";
            int rows = await connection.ExecuteAsync(
                query,
                new { Id = id }
            );
            return rows > 0;
        }

        public async Task<IEnumerable<UserResponseDTO>> GetAllUsers()
        {
            using var connection = _context.CreateConnection();
            string query = @"SELECT Id, Email, FullName, Role, CreatedAtUtc FROM Users";
            return await connection.QueryAsync<UserResponseDTO>(query);
        }

        public async Task<UserResponseDTO?> GetUserById(long id)
        {
            using var connection = _context.CreateConnection();
            string query = @"SELECT Id, Email, FullName, Role, CreatedAtUtc FROM Users WHERE Id = @Id";
            return await connection.QueryFirstOrDefaultAsync<UserResponseDTO>(query, new { Id = id });
        }

        public async Task<bool> UpdateUser(long id, UpdateUserDTO user)
        {
            using var connection = _context.CreateConnection();
            string query = @"
                UPDATE Users
                SET
                    Email = @Email,
                    FullName = @FullName
                WHERE Id = @Id";
            int rows = await connection.ExecuteAsync(
                query,
                new
                {
                    Id = id,
                    user.Email,
                    user.FullName
                }
            );
            return rows > 0;
        }
    }
}
