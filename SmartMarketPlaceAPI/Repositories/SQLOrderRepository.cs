using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SmartMarketPlaceAPI.Data;
using SmartMarketPlaceAPI.Model.Domain;
using SmartMarketPlaceAPI.Model.DTO;

namespace SmartMarketPlaceAPI.Repositories
{
    public class SQLOrderRepository : IOrderRepository
    {
        private readonly MarketDbContext dbcontext;

        public SQLOrderRepository(MarketDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }


        public async Task<(Order? order, string? error)> CreateOrderAsync(string userId, int addressId)
        {
            using var transaction = await dbcontext.Database.BeginTransactionAsync();
            try
            {
                var cart = await dbcontext.Carts
                    .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null || cart.Items.Count == 0)
                    return (null, "Cart is empty or not found");

                if (cart.Items.Any(i => i.Product.Quantity < i.Quantity))
                    return (null, "One or more products in the cart do not have enough stock");

                if (cart.Items.Any(i => i.Quantity <= 0))
                    return (null, "One or more products in the cart have invalid quantity");
                var pendingStatus = await dbcontext.OrderStatuses
                                .FirstOrDefaultAsync(x => x.Status == "Pending");
                var order = new Order
                {
                    UserId = userId,
                    OrderDate = DateTime.UtcNow,
                    TotalPriceinUSD = 0
                };
                order.OrderStatusId = pendingStatus.OrderStatusId;
                order.OrderStatus = pendingStatus;

                var address = await dbcontext.UserAddresses.FirstOrDefaultAsync(x => x.UserId == userId && x.Id == addressId);

                if (address != null)
                    order.UserAddressId = address.Id;
                else
                    return (null, "There is no such address for this user.");

                for (int i = 0; i < cart.Items.Count; i++)
                {

                    var cartItem = cart.Items[i];
                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = cartItem.ProductId,
                        Quantity = cartItem.Quantity,
                        UnitPriceInUsd = cartItem.Product.Price,
                        ProductName = cartItem.Product.ProductName,
                    });
                    order.TotalPriceinUSD += cartItem.Quantity * cartItem.Product.Price;
                    cartItem.Product.Quantity -= cartItem.Quantity; // Update stock

                }

                await dbcontext.Orders.AddAsync(order);
                dbcontext.CartItems.RemoveRange(cart.Items);
                await dbcontext.SaveChangesAsync();
                await transaction.CommitAsync();
                return (order, null);
            }

            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (null, $"An error occurred while creating the order: {ex.Message}");
            }
        }


        public async Task<(Order? order, string? error)> CancelOrderAsync(Order order)
        {
            using var transaction = await dbcontext.Database.BeginTransactionAsync();

            try
            {
                var cancelledStatus = await dbcontext.OrderStatuses
                    .FirstOrDefaultAsync(x => x.Status == "Cancelled");

                if (cancelledStatus == null)
                    return (null, "Order status configuration error.");

                var notPaidStatus = await dbcontext.PaymentStatuses
                    .FirstOrDefaultAsync(x => x.Status == "Not Paid");

                if (notPaidStatus == null)
                    return (null, "Payment status configuration error.");

                if (order.OrderStatus.Status == "Cancelled")
                    return (null, "Order is already cancelled");

                if (order.OrderStatus.Status == "Delivered")
                    return (null, "Delivered orders cannot be cancelled");

                if (order.OrderStatus.Status == "Shipped")
                    return (null, "Shipped orders cannot be cancelled");

                if (order.OrderStatus.Status == "Processing")
                {
                    var payment = await dbcontext.Payments
                        .FirstOrDefaultAsync(x => x.OrderId == order.Id);

                    if (payment == null)
                        return (null, "Payment record not found.");

                    payment.PaymentStatusId = notPaidStatus.Id;
                    payment.PaymentStatus = notPaidStatus;
                }

                // Pending orders simply skip the payment part.

                order.OrderStatusId = cancelledStatus.OrderStatusId;
                order.OrderStatus = cancelledStatus;
                order.CancelledAt = DateTime.UtcNow;

                foreach (var item in order.OrderItems)
                {
                    item.Product.Quantity += item.Quantity;
                }

                await dbcontext.SaveChangesAsync();
                await transaction.CommitAsync();

                return (order, null);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (null, $"An error occurred while cancelling the order: {ex.Message}");
            }
        }


        public async Task<Order?> GetOrderByIdAsync(int orderId)
        {
            var order = await dbcontext.Orders.Include(x => x.OrderStatus).Include(x => x.OrderItems).ThenInclude(x => x.Product).FirstOrDefaultAsync(x => x.Id == orderId);
            return order;
        }

        public async Task<(Order? order, string? error)> GetOrderByIdUserAsync(int orderId, string userId)
        {
            var order = await dbcontext.Orders
                .Include(x => x.OrderStatus)
                .Include(x => x.OrderItems)
                    .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync(x => x.Id == orderId && x.UserId == userId);

            if (order == null)
                return (null, "Order not found or access denied");
            

            return (order, null);
        }
        public async Task<List<Order>?> GetOrdersByUserIdAsync(string userId)
        {
            var orders = await dbcontext.Orders
                .Where(i => i.UserId == userId)
                .Include(x => x.OrderItems)
                .Include(x=>x.OrderStatus)
                .ToListAsync();
            return orders;
        }


        public async Task<(Order? order, string? error)> UpdateOrderStatusAsync(Order order, OrderStatus orderStatus)
        {
            var neworderstatus = await dbcontext.OrderStatuses
                .FirstOrDefaultAsync(x => x.Status==orderStatus.Status);

            if (neworderstatus == null)
                  return (null, "Invalid order status");
            

            if (order.OrderStatus.Status == "Pending")
                return (null, "Order must be paid before admin can update status");

            if(order.OrderStatus.Status == "Cancelled")
                return (null, "Cancelled orders cannot be updated");


            var validTransitions = new Dictionary<string, string>
            {
                { "Processing", "Shipped" },
                { "Shipped", "Delivered" }        // Delivered has no transitions
            };

            if (!validTransitions.ContainsKey(order.OrderStatus.Status) || validTransitions[order.OrderStatus.Status] != neworderstatus.Status)
                return (null, $"Invalid status transition from {order.OrderStatus.Status} to {neworderstatus.Status}");
            

            order.OrderStatusId = neworderstatus.OrderStatusId;
            order.OrderStatus = neworderstatus;

            await dbcontext.SaveChangesAsync();

            return (order, null);

        }
    }
}
