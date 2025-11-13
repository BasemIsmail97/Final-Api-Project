using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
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
    [Authorize]
    public class BasketController(IServiceManger _serviceManger) : ApiController
    {
        [HttpGet]
        public async Task<ActionResult<BasketDto>> GetBasketAsync(string id)
       => Ok(await _serviceManger.BasketService.GetBasketAsync(id));

        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basketDto)
            => Ok(await _serviceManger.BasketService.CreateOrUpdateBasketAsync(basketDto));
        [HttpDelete("{id }")]   
        public async Task<ActionResult> DeleteBasket(string id)
        {
            await _serviceManger.BasketService.DeleteBasketAsync(id);
            return NoContent(); 
        }


    }
}
