using ECommerce_API.DTOs.Order;
using ECommerce_API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrder _order;
        public OrdersController(IOrder order)
        {
            _order = order;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var result = await _order.GetAllOrders();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(long id)
        {
            var result = await _order.GetOrderById(id);
            if (result == null)
            {
                return NotFound("Order not found");
            }                
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderDTO order)
        {
            long newId = await _order.CreateOrder(order);
            return Ok(new
            {
                Message = "Order created successfully",
                Id = newId
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(long id, UpdateOrderDTO order)
        {
            bool result = await _order.UpdateOrder(id, order);
            if (!result)
            {
                return NotFound("Order not found");
            }
            return Ok("Order updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(long id)
        {
            bool result = await _order.DeleteOrder(id);
            if (!result)
            {
                return NotFound("Order not found");
            }                
            return Ok("Order deleted successfully");
        }
    }
}