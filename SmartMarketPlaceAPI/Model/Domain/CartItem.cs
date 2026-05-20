using System.ComponentModel.DataAnnotations.Schema;

namespace SmartMarketPlaceAPI.Model.Domain
{
    public class CartItem
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public int CartId { get; set; }
        public Cart Cart { get; set; }
        public Guid ProductId { get; set; }
        public Product Product { get; set; }

    }
}
