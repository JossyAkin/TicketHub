using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using TicketHub.Application.Common.Models;
using TicketHub.Application.Features.Auth;

namespace TicketHub.Api.Controllers
{
    [Route("api/auth")]
    public class AuthController :BaseController
    {
        
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<UserDto>>> Register(RegisterDto dto)
        {
            return Result(await _authService.RegisterAsync(dto));
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status401Unauthorized)]

        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login(LoginDto dto)
        {
            return Result(await _authService.LoginAsync(dto));
        }

        [Authorize]
        [HttpGet("me")]
        public ActionResult<ApiResponse<object>> Me()
        {
            var data = new
            {
                UserId = User.FindFirstValue(JwtRegisteredClaimNames.Sub),
                Email = User.FindFirstValue(JwtRegisteredClaimNames.Email),
                Role = User.FindFirstValue("role")
            };
            return Result(ApiResponse<object>.Ok(data, "Current user"));
        }


    }
}