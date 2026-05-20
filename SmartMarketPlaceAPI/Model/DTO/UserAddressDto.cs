using Microsoft.AspNetCore.Identity;

namespace SmartMarketPlaceAPI.Model.DTO
{
    public class UserAddressDto
    {
        public int Id { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string PostalCode { get; set; }
        public bool IsDefault { get; set; }
        
        public IdentityUser User { get; set; }

    }
}
