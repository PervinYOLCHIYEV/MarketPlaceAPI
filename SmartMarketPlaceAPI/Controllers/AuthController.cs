using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using SmartMarketPlaceAPI.Data;
using SmartMarketPlaceAPI.Model.DTO;
using SmartMarketPlaceAPI.Repositories;

namespace SmartMarketPlaceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase

    {
        private readonly UserManager<IdentityUser> userManager;

        private readonly ITokenRepository tokenRepository;
        public AuthController(UserManager<IdentityUser> userManager, ITokenRepository tokenRepository)
        {
            this.userManager = userManager;
            this.tokenRepository = tokenRepository;
           
        }
        //Register
        [HttpPost]
        [Route("Register")]

        public async Task<IActionResult> Register([FromBody] UserRegisterRequestDto userRegisterRequestDto)
        {
          
                var identityUser = new IdentityUser
                {
                    UserName = userRegisterRequestDto.UserName,
                    Email = userRegisterRequestDto.UserName
                };

                var identityResult = await userManager.CreateAsync(identityUser, userRegisterRequestDto.Password);
                if (identityResult.Succeeded)
                {
                    if (userRegisterRequestDto.Roles != null && userRegisterRequestDto.Roles.Any())
                    {
                        identityResult = await userManager.AddToRolesAsync(identityUser, userRegisterRequestDto.Roles);
                        if (identityResult.Succeeded)
                        {  
                            return Ok(identityResult);
                        }

                         return BadRequest(identityResult.Errors);
                    }
                    return BadRequest("There are no any roles in the list  ");
                }
                else return BadRequest(identityResult.Errors);
        }

        //Login
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] UserLoginRequestDto userLoginRequestDto)
        {
            if (userLoginRequestDto != null)
            {
                var user = await userManager.FindByEmailAsync(userLoginRequestDto.UserName);
                if (user != null)
                {
                    var result = await userManager.CheckPasswordAsync(user, userLoginRequestDto.Password);
                    if (result)
                    {
                        var roles = await userManager.GetRolesAsync(user);
                        if (roles.Any())
                        {
                            var token = tokenRepository.CreateToken(user, roles.ToList());
                            var response = new LoginResponseDto
                            {
                                Token = token
                            };
                            return Ok(response);
                        }
                        else return BadRequest("Something went wrong");
                    }
                    else return BadRequest("Password is incorrect");
                }
                return NotFound("User not found");
            }
            return BadRequest("Something went wrong");
        }
    }
}
