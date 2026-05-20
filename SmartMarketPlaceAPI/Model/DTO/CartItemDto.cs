using SmartMarketPlaceAPI.Model.Domain;

namespace SmartMarketPlaceAPI.Model.DTO
{
    public class CartItemDto
    {
        public int Id { get; set; }    
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string ProductName { get; set; }
        public int CartId { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;
        public Guid ProductId { get; set; }
    }
}
