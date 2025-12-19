using Microsoft.AspNetCore.Mvc;
using Presentation;
using Services.Abstraction;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentaion
{
    public class PaymentController(IServiceManager serviceManager):ApiController
    {
        [HttpPost("{basketId}")]
        public async Task<ActionResult<BasketDto>>  CreateOrUpdatePaymentIntent(string basketId)
        {
            var result= await serviceManager.PaymentService.CreateOrUpdatePaymnetIntentAsync(basketId);
            return Ok(result);
        }

        [HttpPost("WebHook")]
        public async Task<IActionResult> WebHook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            await serviceManager.PaymentService.UpdatePaymnetStatus(json,
                Request.Headers["Stripe-Signature"]!);
            return new EmptyResult();
        }

    }
}
