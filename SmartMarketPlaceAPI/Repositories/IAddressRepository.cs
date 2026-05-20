using SmartMarketPlaceAPI.Model.Domain;
using SmartMarketPlaceAPI.Model.DTO;

namespace SmartMarketPlaceAPI.Repositories
{
    public interface IAddressRepository
    {
        Task<UserAddress?> AddUserAddressByUserIdAsync(string userId,UserAddress addUserAddressDto);
        Task<List<UserAddress>?> GetUserAddressesByUserIdAsync(string userId);
        Task<UserAddress?> GetUserAddressByIdAsync(string userId, int id);
        Task<UserAddress?> UpdateUserAddressByIdAsync(string userId,int id , UserAddress userAddress);
        Task<UserAddress?> GetDefaultAddressAsync(string userId);
        Task<(UserAddress? useraddress, string? error)> SetDefaultAddressAsync(string userId, int id);
        Task<(UserAddress? useraddress, string? error)> DeleteUserAddressByIdAsync(string userId, int id);
        
    }
}
