using SmartMarketPlaceAPI.Model.Domain;

namespace SmartMarketPlaceAPI.Model.DTO
{
    public class ProductDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        //Navigation property to Category
        public CategoryDto Category { get; set; }
    }
}
