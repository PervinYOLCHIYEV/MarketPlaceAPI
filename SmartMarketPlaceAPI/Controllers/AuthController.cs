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
        private readonly MarketAuthDbContext marketAuthDbContext;

        public AuthController(UserManager<IdentityUser> userManager, ITokenRepository tokenRepository , MarketAuthDbContext marketAuthDbContext)
        {
            this.userManager = userManager;
            this.tokenRepository = tokenRepository;
            this.marketAuthDbContext = marketAuthDbContext;


        }
        //Register
        [HttpPost]
        [Route("Register")]

        public async Task<IActionResult> Register([FromBody] UserRegisterRequestDto userRegisterRequestDto)
        {
          
            using var transaction = await marketAuthDbContext.Database.BeginTransactionAsync();

            try
            {
                var identityUser = new IdentityUser
                {
                    UserName = userRegisterRequestDto.UserName,
                    Email = userRegisterRequestDto.UserName
                };

                var identityResult = await userManager.CreateAsync(
                    identityUser,
                    userRegisterRequestDto.Password);

                if(!identityResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return BadRequest(identityResult.Errors);
                }

                if(userRegisterRequestDto.Roles == null && !userRegisterRequestDto.Roles.Any())
                {
                        await transaction.RollbackAsync();
                    return BadRequest("No roles were provided.");
                }

                identityResult = await userManager.AddToRolesAsync(identityUser, userRegisterRequestDto.Roles);

                if (!identityResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return BadRequest(identityResult.Errors);
                }

                await transaction.CommitAsync();
                return Ok("User registered successfully.");

            }
            catch(Exception ex)
            {
                await transaction.RollbackAsync();

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Message = "An unexpected error occurred.",
                    Error = ex.Message
                });
            }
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
