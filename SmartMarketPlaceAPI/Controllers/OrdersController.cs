using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Configuration.UserSecrets;
using SmartMarketPlaceAPI.Model.Domain;
using SmartMarketPlaceAPI.Model.DTO;
using SmartMarketPlaceAPI.Repositories;

namespace SmartMarketPlaceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderRepository orderrepository;
        private readonly IMapper mapper;
        public OrdersController(IOrderRepository orderrepository, IMapper mapper)
        {
            this.orderrepository = orderrepository;
            this.mapper = mapper;
        }


        [HttpPost]
        [Authorize(Roles = "User")]
        [Route("{addressId:int}")]
        public async Task<IActionResult> CreateOrder([FromRoute] int addressId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized("Unauthorized user . Id not found");
            }
            var response = await orderrepository.CreateOrderAsync(userId, addressId);
            if (response.error != null)
            {
                return BadRequest(response.error);
            }
            var responseorder = mapper.Map<OrderDto>(response.order);
            return CreatedAtAction(nameof(GetOrderById), new { orderId = responseorder.Id }, responseorder);
        }


        [HttpGet]
        [Authorize(Roles = "User")]
        [Route("my-orders")]
        public async Task<IActionResult> GetOrders()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized("Unauthorized user . Id not found");
            }
            var response = await orderrepository.GetOrdersByUserIdAsync(userId);
            return Ok(mapper.Map<List<OrderDto>>(response));
        }


        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        [Route("{orderId:int}")]
        public async Task<IActionResult> GetOrderById([FromRoute] int orderId)
        {
            var userId= User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized("Unauthorized user . Id not found");
            }
            Order? order;
            if(User.IsInRole("Admin"))
            {
                order = await orderrepository.GetOrderByIdAsync(orderId);
            }
            else
            {
                var orderResponse = await orderrepository.GetOrderByIdUserAsync(orderId, userId);
                if (orderResponse.error != null)
                {
                    return NotFound(orderResponse.error);
                }
                order = orderResponse.order;
            }

            if (order == null)
            {
                return NotFound("Order not found");
            }
            return Ok(mapper.Map<OrderDto>(order));
        }

        
        [HttpPut]
        [Authorize(Roles = "Admin")]
        [Route("{orderId:int}/status")]
        public async Task<IActionResult> UpdateOrderStatus([FromRoute] int orderId, [FromBody] UpdateOrderStatusDto updateOrderStatusDto)
        {
            var order = await orderrepository.GetOrderByIdAsync(orderId);
            if (order == null)
            {
                return NotFound("Order not found");
            }
            var status = mapper.Map<OrderStatus>(updateOrderStatusDto);
            var response = await orderrepository.UpdateOrderStatusAsync(order, status);
            if (response.error != null)
            {
                return BadRequest(response.error);
            }
            return Ok(mapper.Map<OrderDto>(response.order));
        }


        [HttpPut]
        [Authorize(Roles = "User")]
        [Route("{orderId:int}/cancel")]
        public async Task<IActionResult> CancelOrder([FromRoute] int orderId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
                return Unauthorized("Unauthorized user . Id not found");

            var resultorder = await orderrepository.GetOrderByIdUserAsync(orderId, userId);
            if (resultorder.error != null)
            {
                return NotFound(resultorder.error);
            }

            var response = await orderrepository.CancelOrderAsync(resultorder.order);
           if(response.error != null)
            {
                return BadRequest(response.error);
            }
            return Ok(mapper.Map<OrderDto>(response.order));
        }
    }
}


