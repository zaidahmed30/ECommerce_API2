using ECommerce_API.DTOs.OrderItem;
using ECommerce_API.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemsController : ControllerBase
    {
        private readonly IOrderItem _orderItem;
        public OrderItemsController(IOrderItem orderItem)
        {
            _orderItem = orderItem;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrderItems()
        {
            var result = await _orderItem.GetAllOrderItems();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderItemById(long id)
        {
            var result = await _orderItem.GetOrderItemById(id);
            if (result == null)
            {
                return NotFound("Order item not found");
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderItem(CreateOrderItemDTO orderItem)
        {
            long newId = await _orderItem.CreateOrderItem(orderItem);
            return Ok(new
            {
                Message = "Order item created successfully",
                Id = newId
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrderItem(long id, UpdateOrderItemDTO orderItem)
        {
            bool result = await _orderItem.UpdateOrderItem(id, orderItem);
            if (!result)
            {
                return NotFound("Order item not found");
            }
            return Ok("Order item updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderItem(long id)
        {
            bool result = await _orderItem.DeleteOrderItem(id);
            if (!result)
            {
                return NotFound("Order item not found");
            }
            return Ok("Order item deleted successfully");
        }
    }
}
