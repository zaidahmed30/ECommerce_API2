using System.ComponentModel.DataAnnotations;

namespace ECommerce_API.DTOs.OrderItem
{
    public class UpdateOrderItemDTO
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
