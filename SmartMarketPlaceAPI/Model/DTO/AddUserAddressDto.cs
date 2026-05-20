using System.ComponentModel.DataAnnotations;

namespace SmartMarketPlaceAPI.Model.DTO
{
    public class AddUserAddressDto
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Street { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string City { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string State { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string Country { get; set; }

        [Required]
        [RegularExpression(@"^[A-Za-z0-9\- ]{3,10}$",
            ErrorMessage = "Postal code must be 3-10 characters (letters or digits)")]
        public string PostalCode { get; set; }
    }
}
