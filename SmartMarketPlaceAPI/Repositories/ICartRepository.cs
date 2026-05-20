using SmartMarketPlaceAPI.Model.Domain;

namespace SmartMarketPlaceAPI.Repositories
{
    public interface ICartRepository
    {
        Task<Cart?> GetOrCreateCartAsync(string userId);
        Task<(Cart? cart, string? error)> AddToCartAsync(CartItem item , Cart cart);
        Task<(Cart? cart , string? error)> UpdateCartItemAsync(CartItem item, Cart cart);
        Task<(Cart? cart, string? error)> RemoveFromCartAsync(CartItem item, Cart cart);
        Task<string> DeleteCartAsync(string userId);
 

    }
}
