using SmartMarketPlaceAPI.Model.Domain;

namespace SmartMarketPlaceAPI.Model.DTO
{
    public class OrderDto
    {
        public int Id { get; set; }
        public decimal TotalPriceinUSD { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? CancelledAt { get; set; }
        public List<OrderItemDto> OrderItems { get; set; } = new List<OrderItemDto>();
        public OrderStatusDto Status { get; set; }
    }
}
