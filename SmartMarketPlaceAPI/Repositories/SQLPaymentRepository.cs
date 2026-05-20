using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using SmartMarketPlaceAPI.Data;
using SmartMarketPlaceAPI.Model.Domain;
using SmartMarketPlaceAPI.Model.DTO;

namespace SmartMarketPlaceAPI.Repositories
{
    public class SQLPaymentRepository : IPaymentRepository
    {
        private readonly MarketDbContext dbContext;

        public SQLPaymentRepository(MarketDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        //Pay for order with Id
        public async Task<(Payment? payment, string? error)> CreatePaymentAsync(string userId, BankCardDto card , int orderId)
        {
           var order = await dbContext.Orders.Include(x=>x.OrderItems).Include(x => x.OrderStatus).
                FirstOrDefaultAsync(x=>x.UserId == userId && x.OrderStatus.Status=="Pending" && x.Id ==orderId);

            if (order == null)
            {
                return (null, "No pending order found");
            }

            // 1. Fake validation 
            if (string.IsNullOrEmpty(card.CardNumber) ||
        string.IsNullOrEmpty(card.CVV))
            {
                return (null, "Invalid card details");
            }

            // 2. Create payment
            var payment = new Payment
            {
                OrderId = order.Id,
                Amount = order.TotalPriceinUSD,
                PaidAt = DateTime.UtcNow,
                PaymentStatusId = 1 ,
            };

            var processingStatus = await dbContext.OrderStatuses
            .FirstOrDefaultAsync(x => x.Status == "Processing");

            if (processingStatus == null)
            {
                return (null, "Order status configuration error");
            }


            // 3. Update order status AFTER payment
            order.OrderStatusId = processingStatus.OrderStatusId;    //Processing

            await dbContext.Payments.AddAsync(payment);
            await dbContext.SaveChangesAsync();
            return (payment, null);
        }

        public async Task<List<Payment>?> GetAllPaymentsAsync()
        {
            return await dbContext.Payments.Include(x=> x.PaymentStatus).Include(x => x.Order).ToListAsync();
        }

        public async Task<Payment?> GetPaymentByIdAsync(string userId, int orderId)
        {
            return await dbContext.Payments.Include(x => x.PaymentStatus).Include(x => x.Order).FirstOrDefaultAsync(x=> x.OrderId == orderId && x.Order.UserId==userId);
        }

        public async Task<List<Payment>?> GetPaymentsAsync(string userId)
        {
            var payments = await  dbContext.Payments.Include(x=>x.Order).Include(x => x.PaymentStatus).Where(x=>x.Order.UserId == userId).ToListAsync();
            return payments;
        }


    }
}
