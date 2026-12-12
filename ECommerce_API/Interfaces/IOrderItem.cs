using ECommerce_API.DTOs.OrderItem;

namespace ECommerce_API.Interfaces
{
    public interface IOrderItem
    {
        Task<IEnumerable<OrderItemResponseDTO>> GetAllOrderItems();
        Task<OrderItemResponseDTO?> GetOrderItemById(long id);
        Task<long> CreateOrderItem(CreateOrderItemDTO orderItem);
        Task<bool> UpdateOrderItem(long id, UpdateOrderItemDTO orderItem);
        Task<bool> DeleteOrderItem(long id);
    }
}
