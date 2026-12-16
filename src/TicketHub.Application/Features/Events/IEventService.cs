using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using TicketHub.Application.Common.Models;

namespace TicketHub.Application.Features.Events
{
    public interface IEventService
    {
        Task<ApiResponse<List<EventDto>>> GetAllAsync();
        Task<ApiResponse<EventDto>> GetByIdAsync(Guid id);
        Task<ApiResponse<EventDto>> CreateAsync(CreateEventDto dto, string organizerId);
    }
}