using Dapper;
using ECommerce_API.Data;
using ECommerce_API.DTOs.OrderItem;
using ECommerce_API.Interfaces;

namespace ECommerce_API.Services
{
    public class OrderItemService : IOrderItem
    {
        private readonly DapperContext _context;
        public OrderItemService(DapperContext context)
        {
            _context = context;
        }
        public async Task<long> CreateOrderItem(CreateOrderItemDTO orderItem)
        {
            using var connection = _context.CreateConnection();
            string query = @"
                INSERT INTO OrderItems
                (
                    OrderId,
                    ProductId,
                    Quantity,
                    UnitPrice
                )
                OUTPUT INSERTED.Id
                VALUES
                (
                    @OrderId,
                    @ProductId,
                    @Quantity,
                    @UnitPrice
                )";
            return await connection.QuerySingleAsync<long>(query, orderItem);
        }

        public async Task<bool> DeleteOrderItem(long id)
        {
            using var connection = _context.CreateConnection();
            string query = @"DELETE FROM OrderItems WHERE Id = @Id";
            int rows = await connection.ExecuteAsync(
                query,
                new { Id = id }
            );
            return rows > 0;
        }

        public async Task<IEnumerable<OrderItemResponseDTO>> GetAllOrderItems()
        {
            using var connection = _context.CreateConnection();
            string query = @"
                SELECT
                    Id,
                    OrderId,
                    ProductId,
                    Quantity,
                    UnitPrice
                FROM OrderItems";
            return await connection.QueryAsync<OrderItemResponseDTO>(query);
        }

        public async Task<OrderItemResponseDTO?> GetOrderItemById(long id)
        {
            using var connection = _context.CreateConnection();
            string query = @"
                SELECT
                    Id,
                    OrderId,
                    ProductId,
                    Quantity,
                    UnitPrice
                FROM OrderItems
                WHERE Id = @Id";
            return await connection.QueryFirstOrDefaultAsync<OrderItemResponseDTO>(query, new { Id = id });
        }

        public async Task<bool> UpdateOrderItem(long id, UpdateOrderItemDTO orderItem)
        {
            using var connection = _context.CreateConnection();
            string query = @"UPDATE OrderItems SET Quantity = @Quantity WHERE Id = @Id";
            int rows = await connection.ExecuteAsync(
                query,
                new
                {
                    Id = id,
                    orderItem.Quantity
                }
            );
            return rows > 0;
        }
    }
}
