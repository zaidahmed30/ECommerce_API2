namespace ECommerce_API.DTOs.Address
{
    public class AddressResponseDTO
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string AddressLine { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
    }
}
