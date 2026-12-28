using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using TicketHub.Application.Common.Models;

namespace TicketHub.Application.Features.TicketTypes
{
    public interface ITicketTypeService
    {
        Task<ApiResponse<List<TicketTypeDto>>> GetByEventAsync(Guid eventId);
        Task<ApiResponse<TicketTypeDto>> CreateAsync(Guid eventId, CreateTicketTypeDto dto, string userId);
        Task<ApiResponse<TicketTypeDto>> UpdateAsync(Guid eventId, Guid id, UpdateTicketTypeDto dto, string userId);
        Task<ApiResponse<bool>> DeleteAsync(Guid eventId, Guid id, string userId);
    }
}