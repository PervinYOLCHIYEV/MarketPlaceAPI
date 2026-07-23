using System.Runtime.InteropServices;
using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SmartMarketPlaceAPI.Model.DTO;
using SmartMarketPlaceAPI.Repositories;

namespace SmartMarketPlaceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentRepository repository;

        private readonly IMapper mapper;

        public PaymentsController(IPaymentRepository repository , IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }
        [HttpPost]
        [Authorize(Roles = "User")]
        [Route("pay/{orderId:int}")]
        public async Task<IActionResult> Pay([FromBody]BankCardDto bankCardDto, [FromRoute] int orderId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
                return Unauthorized("User is not authenticated");
            
            var pay= await repository.CreatePaymentAsync(userId , bankCardDto , orderId);

            if (pay.payment == null)
                return BadRequest(pay.error);
           
            return Ok(mapper.Map<PaymentDto>(pay.payment));
        }

        [HttpGet]
        [Authorize(Roles = "User")]
        [Route("/my-payments")]
        public async Task<IActionResult> GetPayments()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
                return Unauthorized("User is not authenticated");
            
            var payments = await repository.GetPaymentsAsync(userId);

            return Ok(mapper.Map<List<PaymentDto>>(payments));
        }

        [HttpGet]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> GetAllPayments()
        {
           
            var payments = await repository.GetAllPaymentsAsync(); 
            return Ok(mapper.Map<List<PaymentDto>>(payments));
            
        }

        [HttpGet]
        [Authorize(Roles = "User")]
        [Route("get-payment-info/{paymentId:int}")]
        public async Task<IActionResult> GetPaymentById(int paymentId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
                return Unauthorized("User is not authenticated");
            
            var payemnt = await repository.GetPaymentByIdAsync(userId , paymentId);

            if (payemnt == null)
                return NotFound();

            return Ok(mapper.Map<PaymentDto>(payemnt));
        }
    }
}
