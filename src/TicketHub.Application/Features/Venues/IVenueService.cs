using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TicketHub.Application.Common.Models;
using TicketHub.Application.Features.Venues;

namespace TicketHub.Application.Features.Venues
{
    public interface IVenueService
    {
         Task <ApiResponse<List<VenueDto>>> GetAllAsync();
         Task <ApiResponse<VenueDto>> GetByIdAsync(Guid id);
         Task <ApiResponse<VenueDto>> CreateAsync(CreateVenueDto dto);
         Task <ApiResponse<VenueDto>> UpdateAsync(Guid id, UpdateVenueDto dto);
         Task <ApiResponse<bool>> DeleteAsync(Guid id);
    }
}