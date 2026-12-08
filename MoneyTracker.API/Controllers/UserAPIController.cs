using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoneyTracker.Application.DTOs.UserDTOs;
using MoneyTracker.Application.Auth.Commands.Login;
using MoneyTracker.Application.Auth.Commands.Register;
using MoneyTracker.Application.Auth.Commands.RefreshTokenAsync;

namespace MoneyTracker.API.Controllers
{
    [Route("api/UserController")]
    [ApiController]
    [AllowAnonymous]
    public class UserAPIController : ControllerBase
    {
        private readonly IMediator _mediater;
        public UserAPIController(IMediator mediator)
        {
            _mediater = mediator;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterUserDto dto)
        {
            if(dto == null)
            {
                return BadRequest("Invalid user data.");
            }
            var result = await _mediater.Send(new RegisterCommand(dto));
            SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);
            return Ok(result);
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginUserDto dto)
        {
            if (dto == null)
            {
                return BadRequest("Invalid user data.");
            }
            var result = await _mediater.Send(new LoginCommand(dto));
            if (!string.IsNullOrEmpty(result.RefreshToken))
            {
                SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);
            }
            return Ok(result);
        }
        [HttpGet("RefreshToken")]
        public async Task<IActionResult> RefreshToken()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            if (string.IsNullOrEmpty(refreshToken))
            {
                return BadRequest("Refresh token is missing.");
            }
            var result = await _mediater.Send(new RefreshTokenAsyncCommand(refreshToken));
            if (!result.IsAuthenticated)
                return BadRequest(result);
           SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);
            return Ok(result);
        }
        private void SetRefreshTokenInCookie(string refreshToken, DateTime expires)
        {
            var cookieOptions = new CookieOptions()
            {
                HttpOnly = true,
                Expires = expires.ToLocalTime()
            };
            Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
        }
       
    }
}
