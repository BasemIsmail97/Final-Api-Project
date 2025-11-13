using Microsoft.AspNetCore.Mvc;
using Services.Abstraction.Contracts;
using Shared.Dtos.BasketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    public class PaymentsController(IServiceManger _serviceManger) : ApiController
    {
        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdatePaymentIntent([FromQuery] string basketId)
            => Ok(await _serviceManger.paymentSerivcecs.CreateOrUpdatePaymentIntentAsync(basketId));

        [HttpPost("WebHook")]
        public async Task< ActionResult> WebHook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
                var signatureHeader = Request.Headers["Stripe-Signature"];
            await _serviceManger.paymentSerivcecs.UpdatePyamentStatusAsync(json, signatureHeader);
            return new EmptyResult();
        }

    }
}
