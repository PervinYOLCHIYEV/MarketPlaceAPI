namespace SmartMarketPlaceAPI.Model.DTO
{
    public class OrderItemDto
    {
        public int OrderItemId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPriceInUsd { get; set; }
        public decimal TotalPriceInUsd { get; set; }
        public string ProductName { get; set; }
    }
}
