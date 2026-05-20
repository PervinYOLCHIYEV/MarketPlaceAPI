using System.Security.AccessControl;

namespace SmartMarketPlaceAPI.Model.Domain
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPriceInUsd { get; set; }
        public decimal TotalPriceInUsd { get; set; }
        public string ProductName { get; set; }


        //Foreign Keys 
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public Guid ProductId { get; set; }
        public Product Product { get; set; }

    }
}
