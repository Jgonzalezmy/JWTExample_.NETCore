using JWTExample_.NETCore.Domain.Abstractions;
using JWTExample_.NETCore.Domain.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWTExample_.NETCore.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    public class UserAccountController : ControllerBase
    {
        private readonly IUserAccountService _userService;
        public UserAccountController(IUserAccountService userService)
        {
            this._userService = userService;
        }

        [AllowAnonymous]
        [HttpPost("authenticate")]
        public IActionResult Authenticate([FromBody] AuthenticateRequest authenticateRequest)
        {
            var response = _userService.Authentication(authenticateRequest);

            if (string.IsNullOrEmpty(response.AccessToken))
                return BadRequest("Your credentials are not valid");

            return Ok(response);
        }

    }
}
