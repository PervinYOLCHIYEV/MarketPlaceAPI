using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using SmartMarketPlaceAPI.Model.Domain;

namespace SmartMarketPlaceAPI.Model.DTO
{
    public class AddProductDto
    {
        [Required]
        public string ProductName { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public int CategoryId { get; set; }

    }
}
