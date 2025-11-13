using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Services.Abstraction.Contracts;
using Shared.Dtos.IdentityModule;
using Shared.Dtos.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    public class AuthenticationController(IServiceManger _serviceManger) : ApiController
    {
        [HttpPost("Login")]
        public async Task<ActionResult<UserResultDto>> LoginAsync(LoginDto loginDto)
          => Ok( await _serviceManger.AuthenticationService.LoginAsync(loginDto));

        [HttpPost("register")]
        public async Task<ActionResult<UserResultDto>> RegisterAsync(RegisterDto registerDto)
       =>Ok( await _serviceManger.AuthenticationService.RegisterAsync(registerDto));

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<UserResultDto>> GetCurrentUserAsync()
            => Ok(await _serviceManger.AuthenticationService.GetCurrentUserAsync(User.FindFirstValue(ClaimTypes.Email)));
        [HttpGet("Address")]
        [Authorize]
        public async Task<ActionResult<AddressDto>> GetUserAddressAsync()
            => Ok(await _serviceManger.AuthenticationService.GetUserAddressAsync(User.FindFirstValue(ClaimTypes.Email)));
        [HttpGet("emailexists")]
        public async Task<ActionResult<bool>> CheckEmailExistAsync(string userEmail)
            => Ok(await _serviceManger.AuthenticationService.CheckEmailExistAsync(userEmail));
        [Authorize]
        [HttpPut("address")]
        public async Task<ActionResult<AddressDto>> UpdateUserAddressAsunc(AddressDto addressDto)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            return Ok(await _serviceManger.AuthenticationService.UpdateUserAddressAsync(email, addressDto));
        }
            


    }
}
