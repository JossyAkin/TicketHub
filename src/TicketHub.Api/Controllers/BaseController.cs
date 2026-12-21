using System;
using System.Collections.Generic;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TicketHub.Application.Common.Models;

namespace TicketHub.Api.Controllers
{
    [ApiController]
    public  abstract class BaseController : ControllerBase
    {
       protected ActionResult<ApiResponse<T>> Result<T>(ApiResponse<T> response) {
        return StatusCode(response.StatusCode, response);
       }
        protected string CurrentUserId => User.FindFirstValue(JwtRegisteredClaimNames.Sub)!;
    };

   
}