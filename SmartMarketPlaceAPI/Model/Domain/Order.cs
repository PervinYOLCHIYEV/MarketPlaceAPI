using Microsoft.AspNetCore.Identity;

namespace SmartMarketPlaceAPI.Model.Domain
{
    public class Order
    {
        public int Id { get; set; }
        public decimal TotalPriceinUSD { get; set; }
        public DateTime OrderDate { get; set; }

        public DateTime? CancelledAt { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public int UserAddressId { get; set; }
        public UserAddress UserAddress { get; set; }

        //Navigation properties 
        public string UserId { get; set; }
        public IdentityUser User { get; set; }

        public int OrderStatusId { get; set; }
        public OrderStatus OrderStatus { get; set; }
        
    }
}
