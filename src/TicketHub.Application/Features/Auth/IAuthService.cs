using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using TicketHub.Application.Common.Models;

namespace TicketHub.Application.Features.Auth
{
    public interface IAuthService
    {
        Task<ApiResponse<UserDto>> RegisterAsync(RegisterDto dto);
        Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto);
    }
}