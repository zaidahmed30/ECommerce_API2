using ECommerce_API.DTOs.Address;
using ECommerce_API.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressesController : ControllerBase
    {
        private readonly IAddress _address;
        public AddressesController(IAddress address)
        {
            _address = address;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAddresses()
        {
            var result = await _address.GetAllAddresses();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAddressById(long id)
        {
            var result = await _address.GetAddressById(id);
            if (result == null)
            {
                return NotFound("Address not found");
            }                
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAddress(CreateAddressDTO address)
        {
            long newId = await _address.CreateAddress(address);
            return Ok(new
            {
                Message = "Address created successfully",
                Id = newId
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAddress(long id, UpdateAddressDTO address)
        {
            bool result = await _address.UpdateAddress(id, address);
            if (!result)
            {
                return NotFound("Address not found");
            }                
            return Ok("Address updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAddress(long id)
        {
            bool result = await _address.DeleteAddress(id);
            if (!result)
            {
                return NotFound("Address not found");
            }                
            return Ok("Address deleted successfully");
        }
    }
}
