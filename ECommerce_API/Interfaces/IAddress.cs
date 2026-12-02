using ECommerce_API.DTOs.Address;

namespace ECommerce_API.Interfaces
{
    public interface IAddress
    {
        Task<IEnumerable<AddressResponseDTO>> GetAllAddresses();
        Task<AddressResponseDTO?> GetAddressById(long id);
        Task<long> CreateAddress(CreateAddressDTO address);
        Task<bool> UpdateAddress(long id, UpdateAddressDTO address);
        Task<bool> DeleteAddress(long id);
    }
}
