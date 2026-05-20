using Microsoft.AspNetCore.Identity;

namespace SmartMarketPlaceAPI.Repositories
{
    public interface ITokenRepository
    {
       string CreateToken(IdentityUser user , List<string> roles);
    }
}
