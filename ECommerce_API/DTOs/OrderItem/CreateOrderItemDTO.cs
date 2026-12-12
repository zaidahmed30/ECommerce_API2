using System.ComponentModel.DataAnnotations;

namespace ECommerce_API.DTOs.OrderItem
{
    public class CreateOrderItemDTO
    {
        [Required]
        public long OrderId { get; set; }
        [Required]
        public long ProductId { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
        [Required]
        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal UnitPrice { get; set; }
    }
}
