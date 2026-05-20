using SmartMarketPlaceAPI.Model.Domain;
using SmartMarketPlaceAPI.Model.DTO;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SmartMarketPlaceAPI.Repositories
{
    public interface IOrderRepository
    {
        Task<(Order? order, string? error)> CreateOrderAsync(string userId , int addressId);
        Task<List<Order>?> GetOrdersByUserIdAsync(string userId);
        Task<Order?> GetOrderByIdAsync(int orderId);
        Task<(Order? order, string? error)> GetOrderByIdUserAsync(int orderId, string userId);
        Task<(Order? order, string? error)> UpdateOrderStatusAsync(Order order, OrderStatus orderStatus);
        Task<(Order? order , string? error)> CancelOrderAsync(Order order);
    }
}
