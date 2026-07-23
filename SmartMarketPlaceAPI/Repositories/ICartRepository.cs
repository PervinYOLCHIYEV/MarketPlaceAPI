using SmartMarketPlaceAPI.Model.Domain;

namespace SmartMarketPlaceAPI.Repositories
{
    public interface ICartRepository
    {
        Task<Cart?> GetCartAsync(string userId);
        Task<Cart> CreateCartAsync(string userId);
        Task<(Cart? cart, string? error)> AddToCartAsync(CartItem item , string  userId);
        Task<(Cart? cart , string? error)> UpdateCartItemAsync(CartItem item, Cart cart);
        Task<(Cart? cart, string? error)> RemoveFromCartAsync(CartItem item, Cart cart);
        Task<string?> DeleteCartAsync(string userId);
 

    }
}
