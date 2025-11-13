using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Abstraction.Contracts;
using Shared.Dtos.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;


namespace Presentation.Controllers
{
    [Authorize]
    public class OrdersController(IServiceManger _serviceManger) :ApiController
    {
        [HttpPost]
       public async Task<ActionResult<OrderRequest>> CreateOrderAsync(OrderRequest orderRequest)
         {
            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            var Order = await _serviceManger.OrderService.CreateOrderAsync(orderRequest, userEmail);
            return Ok(Order);
        }
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrderResult>> GetOrderByIdAsync(Guid id)
        => Ok(await _serviceManger.OrderService.GetOrderByIdAsync(id));
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderResult>>> GetAllOrdersByEmailAsync()
        {
            var uswerEmail = User.FindFirstValue(ClaimTypes.Email);
            return Ok(await _serviceManger.OrderService.GetOrdersByEmailAsync(uswerEmail));
        }
        [HttpGet("deliveryMethods")]
        public async Task<ActionResult<IEnumerable<DeliveryMethodResult>>> GetDeliveryMethodsAsync()
       => Ok(await _serviceManger.OrderService.GetDeliveryMethodsAsync());

    }
}
