using SmartMarketPlaceAPI.Model.Domain;
using SmartMarketPlaceAPI.Model.DTO;

namespace SmartMarketPlaceAPI.Repositories
{
    public interface IPaymentRepository
    {
        Task<(Payment? payment, string? error)>  CreatePaymentAsync(string userId , BankCardDto bankCardDto , int orderId);
        Task<List<Payment>?> GetPaymentsAsync(string userId);
        Task<List<Payment>?> GetAllPaymentsAsync();
        Task<Payment?> GetPaymentByIdAsync(string userId , int paymentId);
    }
}
