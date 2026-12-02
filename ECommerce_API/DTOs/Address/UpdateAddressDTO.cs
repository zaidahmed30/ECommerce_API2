using System.ComponentModel.DataAnnotations;

namespace ECommerce_API.DTOs.Address
{
    public class UpdateAddressDTO
    {
        [Required]
        public string AddressLine { get; set; } = string.Empty;
        [Required]
        public string City { get; set; } = string.Empty;
        [Required]
        public string State { get; set; } = string.Empty;
        [Required]
        public string PostalCode { get; set; } = string.Empty;
        [Required]
        public string Phone { get; set; } = string.Empty;
    }
}
