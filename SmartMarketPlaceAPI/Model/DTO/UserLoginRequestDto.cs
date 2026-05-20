using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;

namespace SmartMarketPlaceAPI.Model.DTO
{
    public class UserLoginRequestDto
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

    }
}
