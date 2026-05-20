using Microsoft.EntityFrameworkCore;

namespace SmartMarketPlaceAPI.Model.Domain
{
    //[Index(nameof(ProductName), IsUnique = true)]
    public class Product
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public int  CategoryId { get; set; }

        //Navigation property to Category
        public Category Category { get; set; }
    }
}
