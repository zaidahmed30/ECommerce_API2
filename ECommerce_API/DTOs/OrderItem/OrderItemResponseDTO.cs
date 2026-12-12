namespace ECommerce_API.DTOs.OrderItem
{
    public class OrderItemResponseDTO
    {
        public long Id { get; set; }
        public long OrderId { get; set; }
        public long ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
