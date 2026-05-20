using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace SmartMarketPlaceAPI.Model.Domain
{
    public class Cart
    {
        public int Id { get; set; }
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        public string UserId { get; set; }
        public IdentityUser User { get; set; }
    }
}
