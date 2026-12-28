using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

using AutoMapper;

using TicketHub.Application.Common.Interfaces;
using TicketHub.Application.Common.Models;
using AutoMapper.QueryableExtensions;
using TicketHub.Domain.Enums;
using TicketHub.Domain.Entities;

namespace TicketHub.Application.Features.TicketTypes
{
    public class TicketTypeService : ITicketTypeService
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public TicketTypeService(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<ApiResponse<TicketTypeDto>> CreateAsync(Guid eventId, CreateTicketTypeDto dto, string userId)
        {
            var ev = await _context.Events
            .Where(e => e.Id == eventId)
            .Include(v => v.Venue)
            .FirstOrDefaultAsync();

            if(ev is null)
            {
                return ApiResponse<TicketTypeDto>.NotFound($"Event with id {eventId} not found.");
            }

            if(ev.OrganizerId != userId)
            {
                return ApiResponse<TicketTypeDto>.Forbidden($"You can only create ticket types for your own event.");
            }

            if(ev.Status == EventStatus.Cancelled || ev.Status == EventStatus.Completed)
            {
                return ApiResponse<TicketTypeDto>.Conflict($"Cannot create ticket types for {ev.Status} events.");
            }

            if (await _context.TicketTypes.AnyAsync(t => t.EventId == eventId && t.Name == dto.Name))
                return ApiResponse<TicketTypeDto>.Conflict($"This event already has a ticket type named '{dto.Name}'.");

            var alreadyAllocated = await _context.TicketTypes
                .Where(t => t.EventId == eventId)
                .SumAsync(t => t.QuantityAvailable);

            if (alreadyAllocated + dto.QuantityAvailable > ev.Venue!.Capacity)
                return ApiResponse<TicketTypeDto>.BadRequest(
                    $"Venue capacity is {ev.Venue.Capacity}. {alreadyAllocated} tickets are already allocated, " +
                    $"so you can add at most {ev.Venue.Capacity - alreadyAllocated} more.");

            var ticketType = _mapper.Map<TicketType>(dto);
            ticketType.EventId = eventId; // otherwise it will be null
            _context.TicketTypes.Add(ticketType);
            await _context.SaveChangesAsync();
            return ApiResponse<TicketTypeDto>.Created(_mapper.Map<TicketTypeDto>(ticketType), "Ticket type created successfully.");
        }

        public async  Task<ApiResponse<bool>> DeleteAsync(Guid eventId, Guid id, string userId)
        {
            var ticketType = await _context.TicketTypes
                .Where(t => t.Id == id && t.EventId == eventId)
                .Include(t => t.Event)
                .FirstOrDefaultAsync();

            if (ticketType is null)
            {
                return ApiResponse<bool>.NotFound($"Ticket type with id {id} for event {eventId} not found.");
            }

            if(ticketType.Event!.OrganizerId != userId)
            {
                return ApiResponse<bool>.Forbidden($"You can only delete ticket types of your own event.");
            }

            if(ticketType.QuantitySold > 0)
            {
                return ApiResponse<bool>.Conflict($"Cannot delete ticket type '{ticketType.Name}' because {ticketType.QuantitySold} tickets have already been sold.");
            }

            if (ticketType.Event.Status == EventStatus.Published)
            {
                var typeCount = await _context.TicketTypes.CountAsync(t => t.EventId == eventId);
                if (typeCount == 1)
                    return ApiResponse<bool>.BadRequest("A published event must keep at least one ticket type.");
            }

            _context.TicketTypes.Remove(ticketType);
            await _context.SaveChangesAsync();
            return ApiResponse<bool>.Ok(true, "Ticket type deleted successfully.");
        }

        public async  Task<ApiResponse<List<TicketTypeDto>>> GetByEventAsync(Guid eventId)
        {
            if(!await _context.Events.AnyAsync(e => e.Id == eventId))
            {
                return ApiResponse<List<TicketTypeDto>>.NotFound($"Event with id {eventId} not found.");
            }

            var ticketTypes = await _context.TicketTypes
               .AsNoTracking()
               .Where(t => t.EventId == eventId)
               .OrderBy(t => t.Price)
               .ProjectTo<TicketTypeDto>(_mapper.ConfigurationProvider)
               .ToListAsync();

            return ApiResponse<List<TicketTypeDto>>.Ok(ticketTypes, "Ticket types retrieved successfully.");

        }

        public async  Task<ApiResponse<TicketTypeDto>> UpdateAsync(Guid eventId, Guid id, UpdateTicketTypeDto dto, string userId)
        {
            var ticketType = await _context.TicketTypes
            .Where(t => t.Id == id && t.EventId == eventId)
                .Include(t => t.Event)
                    .ThenInclude(e => e!.Venue)
                .FirstOrDefaultAsync();

            if(ticketType is null)
            {

                return ApiResponse<TicketTypeDto>.NotFound($"Ticket type with id {id} for event {eventId} not found.");
            }

            var ev = ticketType.Event!;

            if (ev.OrganizerId != userId)
            {
                return ApiResponse<TicketTypeDto>.Forbidden($"You can only create ticket types for your own event.");
            }

            if (ev.Status == EventStatus.Cancelled || ev.Status == EventStatus.Completed)
            {
                return ApiResponse<TicketTypeDto>.Conflict($"Cannot create ticket types for {ev.Status} events.");
            }

            if (await _context.TicketTypes.AnyAsync(t => t.EventId == eventId && t.Name == dto.Name))
                return ApiResponse<TicketTypeDto>.Conflict($"This event already has a ticket type named '{dto.Name}'.");

            if (dto.QuantityAvailable < ticketType.QuantitySold)
                return ApiResponse<TicketTypeDto>.BadRequest(
                    $"{ticketType.QuantitySold} tickets are already sold. Quantity cannot go below that.");

            var otherTypesTotal = await _context.TicketTypes
                .Where(t => t.EventId == eventId && t.Id != id)
                .SumAsync(t => t.QuantityAvailable);

            if (otherTypesTotal + dto.QuantityAvailable > ev.Venue!.Capacity)
                return ApiResponse<TicketTypeDto>.BadRequest(
                    $"Venue capacity is {ev.Venue.Capacity}. Other ticket types use {otherTypesTotal}, " +
                    $"so this one can be at most {ev.Venue.Capacity - otherTypesTotal}.");

            _mapper.Map(dto, ticketType);
            ticketType.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return ApiResponse<TicketTypeDto>.Ok(_mapper.Map<TicketTypeDto>(ticketType), "Ticket type updated successfully.");

        }

    }
}