using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartMarketPlaceAPI.Model.Domain;
using SmartMarketPlaceAPI.Model.DTO;
using SmartMarketPlaceAPI.Repositories;

namespace SmartMarketPlaceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdressesController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IAddressRepository addressrepository;

        public AdressesController(IMapper mapper, IAddressRepository addressrepository)
        {
            this.mapper = mapper;
            this.addressrepository = addressrepository;
        }

        [HttpPost]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> CreateAdress([FromBody] AddUserAddressDto addUserAddressDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized("User is not authenticated");
            }
            var address = mapper.Map<UserAddress>(addUserAddressDto);
            var newaddress = await addressrepository.AddUserAddressByUserIdAsync(userId, address);
            if (newaddress == null)
            {
                return NotFound("Not able to add the adrees , because there is no such user in database");
            }
            return CreatedAtAction(nameof(GetAddressById), new { id = newaddress.Id }, mapper.Map<UserAddressDto>(newaddress));
        }


        [HttpGet]
        [Authorize(Roles = "User")]
        [Route("my-addresses")]
        public async Task<IActionResult> GetAdressesByUserId()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var addresses = await addressrepository.GetUserAddressesByUserIdAsync(userId);
            if (addresses == null || !addresses.Any())
            {
                return BadRequest($"There are no adresses for the user :{userId}");
            }
            return Ok(mapper.Map<List<UserAddressDto>>(addresses));
        }

        [HttpGet]
        [Route("{id:int}")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> GetAddressById([FromRoute] int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized("User is not authenticated");
            }
            var address = await addressrepository.GetUserAddressByIdAsync(userId, id);
            if (address == null)
            {

                return NotFound("Address not exist in DataBase");
            }
            return Ok(mapper.Map<UserAddressDto>(address));
        }



        [HttpGet]
        [Authorize(Roles = "User")]
        [Route("default-address")]
        public async Task<IActionResult> GetDefaultAddress()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized("User is not authenticated");
            }
            var userDefaultAddress = await addressrepository.GetDefaultAddressAsync(userId);
            if (userDefaultAddress == null)
            {
                return NotFound("There is no default address for the user");
            }
            return Ok(mapper.Map<UserAddressDto>(userDefaultAddress));
        }


        [HttpPut]
        [Authorize(Roles = "User")]
        [Route("{id:int}/update")]
        public async Task<IActionResult> UpdateAddressById([FromRoute] int id, [FromBody] UpdateUserAddressDto updateUserAddressDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized("User is not authenticated");
            }
            var address = mapper.Map<UserAddress>(updateUserAddressDto);
            var adressToUpdate = await addressrepository.UpdateUserAddressByIdAsync(userId, id, address);
            if (adressToUpdate == null)
            {
                return NotFound("Address not exist in DataBase");
            }
            return Ok(mapper.Map<UserAddressDto>(adressToUpdate));

        }


        [HttpPut]
        [Authorize(Roles = "User")]
        [Route("{id:int}/set-default")]
        public async Task<IActionResult> SetDefaultAddress([FromRoute] int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized("User is not authenticated");
            }
            var defaultAddress = await addressrepository.SetDefaultAddressAsync(userId, id);
            if (defaultAddress.error != null)
            {
                return NotFound(defaultAddress.error);
            }
            return Ok(mapper.Map<UserAddressDto>(defaultAddress.useraddress));
        }


        [HttpDelete]
        [Authorize(Roles = "User")]
        [Route("{id:int}")]
        public async Task<IActionResult> DeleteAddressById([FromRoute] int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if(userId==null)
            {
                return Unauthorized("User is not authenticated");
            }
            var deleteduserAddress = await addressrepository.DeleteUserAddressByIdAsync(userId, id);
           
            if (deleteduserAddress.useraddress == null)
            {
                return BadRequest(deleteduserAddress.error);
            }
            return Ok(mapper.Map<UserAddressDto>(deleteduserAddress.useraddress));
        }
    }
}

