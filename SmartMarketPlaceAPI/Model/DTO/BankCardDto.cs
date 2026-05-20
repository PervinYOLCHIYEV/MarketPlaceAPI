using System.ComponentModel.DataAnnotations;

namespace SmartMarketPlaceAPI.Model.DTO
{
    public class BankCardDto
    {

        [Required]
        [RegularExpression(@"^\d{16}$", ErrorMessage = "Card number must be 16 digits")]
        public string CardNumber { get; set; }


        [Required]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/\d{2}$",
             ErrorMessage = "Expiry must be MM/YY")]
        public string Expiry { get; set; }


        [Required]
        [RegularExpression(@"^\d{3}$", ErrorMessage = "CVV must be 3 digits")]
        public string CVV { get; set; }
    }
}
