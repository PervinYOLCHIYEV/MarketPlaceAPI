namespace SmartMarketPlaceAPI.Model.DTO
{
    public class UpdateProductDto
    {
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        //Navigation property to Category
        public int CategoryId { get; set; }
    }
}
