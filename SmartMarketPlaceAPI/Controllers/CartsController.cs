using System.Security.Claims;
using AutoMapper;
using Azure;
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
    public class CartsController : ControllerBase
    {
        private readonly ICartRepository repository;
        private readonly IMapper mapper;

        public CartsController(ICartRepository repository, IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "User")]
        [Route("getCart")]
        public async Task<IActionResult> GetCart()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized("User not found in token");
            }
            var cart = await repository.GetCartAsync(userId);
            if(cart == null)
            {
                return NotFound("Cart not found");
            }
            var cartDto = mapper.Map<CartDto>(cart);
            return Ok(cartDto);
        }

        [HttpPost]
        [Route("AddItem")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> AddToCart([FromBody] AddItemDto addItemDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized("User not found in token");
            }
            var item = mapper.Map<CartItem>(addItemDto);
            var response = await repository.AddToCartAsync(item, userId);
            if (response.error != null)
            {
                return BadRequest(response.error);
            }
            var cartDto = mapper.Map<CartDto>(response.cart);
            return Ok(cartDto);
        }

        [HttpPut]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> UpdateItemQuantity([FromBody] UpdateItemDto updateItem)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized("User not found in token");
            }
            var cart = await repository.GetCartAsync(userId);
            if(cart == null)
            {
                return NotFound("Cart not found");
            }
            var item = mapper.Map<CartItem>(updateItem);
            var response = await repository.UpdateCartItemAsync(item, cart);
            if (response.error != null)
            {
                return BadRequest(response.error);
            }
            var cartDto = mapper.Map<CartDto>(response.cart);
            return Ok(cartDto);
        }

        [HttpDelete]
        [Route("removeItem")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> RemoveItemFromCart([FromBody] RemoveItemDto removeItem)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized("User not found in token");
            }

            var cart = await repository.GetCartAsync(userId);

            if(cart == null)
            {
                return NotFound("Cart not found");
            }

            var item = mapper.Map<CartItem>(removeItem);

            var response = await repository.RemoveFromCartAsync(item, cart);

            if(response.error != null)
            {
                return BadRequest(response.error);
            }

            var cartDto = mapper.Map<CartDto>(response.cart);
            return Ok(cartDto);
        }

        [HttpDelete]
        [Route("clear")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> DeleteCart()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if(userId== null)
            {
                return Unauthorized("User not found in token");
            }
            
            var response = await repository.DeleteCartAsync(userId);
            if(response == null)
            {
                return NotFound("Cart not found");
            }
            return Ok(response);  
        }
    }
}
