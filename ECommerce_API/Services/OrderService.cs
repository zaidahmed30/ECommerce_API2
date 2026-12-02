using Dapper;
using ECommerce_API.Data;
using ECommerce_API.DTOs.Order;
using ECommerce_API.Interfaces;

namespace ECommerce_API.Services
{
    public class OrderService : IOrder
    {
        private readonly DapperContext _context;
        public OrderService(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<OrderResponseDTO>>GetAllOrders()
        {
            using var connection = _context.CreateConnection();
            string query = @"
                SELECT
                    Id,
                    OrderNumber,
                    UserId,
                    AddressId,
                    TotalAmount,
                    Status,
                    CreatedAtUtc
                FROM Orders";
            return await connection.QueryAsync<OrderResponseDTO>(query);
        }

        // 2. Get Order By Id
        public async Task<OrderResponseDTO>GetOrderById(long id)
        {
            using var connection = _context.CreateConnection();
            string query = @"
                SELECT
                    Id,
                    OrderNumber,
                    UserId,
                    AddressId,
                    TotalAmount,
                    Status,
                    CreatedAtUtc
                FROM Orders
                WHERE Id = @Id";
            return await connection.QueryFirstOrDefaultAsync<OrderResponseDTO>
                (query, new { Id = id });
        }

        public async Task<long>CreateOrder(CreateOrderDTO order)
        {
            using var connection = _context.CreateConnection();
            string query = @"
                INSERT INTO Orders
                (
                    OrderNumber,
                    UserId,
                    AddressId,
                    TotalAmount,
                    Status,
                    CreatedAtUtc
                )
                OUTPUT INSERTED.Id
                VALUES
                (
                    @OrderNumber,
                    @UserId,
                    @AddressId,
                    @TotalAmount,
                    @Status,
                    @CreatedAtUtc
                )";

            var parameters = new
            {
                OrderNumber = "ORD-" + Guid.NewGuid().ToString("N")
                    .Substring(0, 12).ToUpper(),
                order.UserId,
                order.AddressId,
                order.TotalAmount,
                Status = "Pending",
                CreatedAtUtc = DateTime.UtcNow
            };
            return await connection.QuerySingleAsync<long>(
                query,
                parameters
            );
        }

        public async Task<bool>UpdateOrder(long id, UpdateOrderDTO order)
        {
            using var connection = _context.CreateConnection();
            string query = @"
                UPDATE Orders
                SET
                    AddressId = @AddressId,
                    TotalAmount = @TotalAmount,
                    Status = @Status
                WHERE Id = @Id";

            int rows = await connection.ExecuteAsync(
                query,
                new
                {
                    Id = id,
                    order.AddressId,
                    order.TotalAmount,
                    order.Status
                }
            );
            return rows > 0;
        }

        public async Task<bool> DeleteOrder(long id)
        {
            using var connection = _context.CreateConnection();
            string query = @"DELETE FROM Orders WHERE Id = @Id";
            int rows = await connection.ExecuteAsync(query, new { Id = id });
            return rows > 0;
        }
    }
}
