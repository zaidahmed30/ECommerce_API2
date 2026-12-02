using Dapper;
using ECommerce_API.Data;
using ECommerce_API.DTOs.Address;
using ECommerce_API.Interfaces;

namespace ECommerce_API.Services
{
    public class AddressService : IAddress
    {
        private readonly DapperContext _context;

        public AddressService(DapperContext context)
        {
            _context = context;
        }

        public async Task<long> CreateAddress(CreateAddressDTO address)
        {
            using var connection = _context.CreateConnection();

            string query = @"
                INSERT INTO Addresses
                (
                    UserId,
                    AddressLine,
                    City,
                    State,
                    PostalCode,
                    Phone
                )
                OUTPUT INSERTED.Id
                VALUES
                (
                    @UserId,
                    @AddressLine,
                    @City,
                    @State,
                    @PostalCode,
                    @Phone
                )";

            return await connection.QuerySingleAsync<long>(query, address);
        }

        public async Task<bool> DeleteAddress(long id)
        {
            using var connection = _context.CreateConnection();
            string query = @"DELETE FROM Addresses WHERE Id = @Id";
            int rows = await connection.ExecuteAsync(query, new { Id = id });
            return rows > 0;
        }

        public async Task<AddressResponseDTO?> GetAddressById(long id)
        {
            using var connection = _context.CreateConnection();
            string query = @"
                SELECT
                    Id,
                    UserId,
                    AddressLine,
                    City,
                    State,
                    PostalCode,
                    Phone
                FROM Addresses
                WHERE Id = @Id";
            return await connection.QueryFirstOrDefaultAsync<AddressResponseDTO>(query, new { Id = id });
        }

        public async Task<IEnumerable<AddressResponseDTO>> GetAllAddresses()
        {
            using var connection = _context.CreateConnection();
            string query = @"
                SELECT
                    Id,
                    UserId,
                    AddressLine,
                    City,
                    State,
                    PostalCode,
                    Phone
                FROM Addresses";
            return await connection.QueryAsync<AddressResponseDTO>(query);
        }

        public async Task<bool> UpdateAddress(long id, UpdateAddressDTO address)
        {
            using var connection = _context.CreateConnection();
            string query = @"
                UPDATE Addresses
                SET
                    AddressLine = @AddressLine,
                    City = @City,
                    State = @State,
                    PostalCode = @PostalCode,
                    Phone = @Phone
                WHERE Id = @Id";

            int rows = await connection.ExecuteAsync(
                query,
                new
                {
                    Id = id,
                    address.AddressLine,
                    address.City,
                    address.State,
                    address.PostalCode,
                    address.Phone
                }
            );
            return rows > 0;
        }
    }
}
