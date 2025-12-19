using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Abstraction;
using Shared.Dtos;
using Shared.OrderModels;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace Presentation
{
    public class AuthenticationController(IServiceManager _serviceManager) : ApiController
    {
        [HttpPost("login")]  //BaseUrl/api/Authentication/login
        public async Task<ActionResult<UserResultDto>> Login(LoginDto loginDto)
        {
            var login = await _serviceManager.AuthenticationService.Login(loginDto);
            return Ok(login);
        }
        [HttpPost("register")]  //BaseUrl/api/Authentication/register
        public async Task<ActionResult<UserResultDto>> Register(RegisterDto registerDto)
        {
            var register = await _serviceManager.AuthenticationService.Register(registerDto);
            return Ok(register);
        }
        // CheckEmail(string email) => bool;
        [HttpGet("emailexists")]
        public async Task<ActionResult<bool>> CheckEmail([EmailAddress] string email)
            => Ok(await _serviceManager.AuthenticationService.CheckEmailAsync(email));


        // [Authorize] GetCurrentUser => {email , DisplayName  , token }
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<UserResultDto>> GetCurrentUser()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            return Ok(await _serviceManager.AuthenticationService.GetUserByEmailAsync(email!));
        }
        // [Authorize] Get User Address => AddressDTO 

        [Authorize]
        [HttpGet("Address")]
        public async Task<ActionResult<AddressDTO>> GetAddress()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            return Ok(await _serviceManager.AuthenticationService.GetAddressAsync(email!));
        }
        // [Authorize] Update User Address => AddressDTO 

        [Authorize]
        [HttpPut("Address")]
        public async Task<ActionResult<AddressDTO>> UpdateAddress(AddressDTO addressDTO)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            return Ok(await _serviceManager.AuthenticationService.UpdateAddressAsync(addressDTO, email!));
        }
    }
}
