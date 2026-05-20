using SmartMarketPlaceAPI.Model.Domain;

namespace SmartMarketPlaceAPI.Model.DTO
{
    public class PaymentDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; }

        public OrderDto Order { get; set; }
        public PaymentStatusDto PaymentStatus { get; set; }
    }
}
