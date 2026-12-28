using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using AutoMapper;
using AutoMapper.QueryableExtensions;

using Microsoft.EntityFrameworkCore;

using TicketHub.Application.Common.Interfaces;
using TicketHub.Application.Common.Models;
using TicketHub.Domain.Entities;
using TicketHub.Domain.Enums;

namespace TicketHub.Application.Features.Events
{
    public class EventService : IEventService
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public EventService(IApplicationDbContext context, IMapper mapper)
        {

            _context = context;
            _mapper = mapper;
        }

        public async Task<ApiResponse<List<EventDto>>> GetAllAsync()
        {
            var events = await _context.Events
            .AsNoTracking()
            .OrderBy(e => e.StartsAt)
            .ProjectTo<EventDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
            return ApiResponse<List<EventDto>>.Ok(events, "Events retrieved succesfully");

        }

        public async Task<ApiResponse<EventDto>> GetByIdAsync(Guid id)
        {

            //(1) this method is fine, the cons is that the includes fetches all columns 
            // inckuding the one we dont need and  mapping throws it 
            //away leaving only the dto properties, this reduces database performance optimization

            // var events = await _context.Events
            // .AsNoTracking()
            // .Include(e => e.Category)
            // .Include(e => e.Venue)
            // .FirstOrDefaultAsync(e =>e .Id == id);

            // if(events is null)
            // {
            //     return ApiResponse<EventDto>.NotFound($"event with id {id} not found.");
            // }
            // return ApiResponse<EventDto>.Ok(_mapper.Map<EventDto>(events), "event retrieved succesfully");

            //(2): this works and leads to good database optimization because using 
            //projectTo Makes only one query and only fetches the columns the dto needs

            //ProjectTo has two benefits, and joins are only one of them
            // 1.It only fetches the columns the DTO needs.
            // 2.It adds JOINs if the DTO needs data from related tables.
            var eventDto = await _context.Events
            .AsNoTracking()
            .Where(e => e.Id == id)
            .ProjectTo<EventDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

            if (eventDto is null)
            {
                return ApiResponse<EventDto>.NotFound($"event with id {id} not found.");
            }
            return ApiResponse<EventDto>.Ok(eventDto, "event retrieved succesfully");



        }

        public async Task<ApiResponse<EventDto>> CreateAsync(CreateEventDto dto, string organizerId)
        {
            if (dto.StartsAt <= DateTime.UtcNow)
            {
                return ApiResponse<EventDto>.BadRequest("Event must start in the future.");
            }

            if (dto.EndsAt <= dto.StartsAt)
            {
                return ApiResponse<EventDto>.BadRequest("Event must end after it starts.");
            }

            if (!await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId))
            {
                return ApiResponse<EventDto>.BadRequest($"Category with id {dto.CategoryId} does not exist.");
            }

            if (!await _context.Venues.AnyAsync(v => v.Id == dto.VenueId))
            {
                return ApiResponse<EventDto>.BadRequest($"Venue with id {dto.VenueId} does not exist.");
            }

            var newEvent = _mapper.Map<Event>(dto);
            newEvent.OrganizerId = organizerId;

            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();

            // reload from database to get the category and venue names, since they are not part of the create dto
            var created = await _context.Events
            .AsNoTracking()
            .Where(e => e.Id == newEvent.Id)
            .ProjectTo<EventDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

            return ApiResponse<EventDto>.Created(created!, "Event created succesfully.");
        }

        public async Task<ApiResponse<EventDto>> UpdateAsync(Guid id, UpdateEventDto dto, string userId)
        {
            var existing = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == id);

            if (existing is null)
                return ApiResponse<EventDto>.NotFound($"Event with id {id} not found");

            if (existing.OrganizerId != userId)
                return ApiResponse<EventDto>.Forbidden("sorry,you can only edit your own events.");

            if (existing.Status == EventStatus.Cancelled || existing.Status == EventStatus.Completed)
            {
                return ApiResponse<EventDto>.BadRequest($"A {existing.Status} event cannot be edited.");
            }

            if (dto.StartsAt <= DateTime.UtcNow)
            {
                return ApiResponse<EventDto>.BadRequest("Event must start in the future.");
            }

            if (dto.EndsAt <= dto.StartsAt)
            {
                return ApiResponse<EventDto>.BadRequest("Event must end after it starts.");
            }

            if (!await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId))
            {
                return ApiResponse<EventDto>.BadRequest($"Category with id {dto.CategoryId} does not exist.");
            }

            if (!await _context.Venues.AnyAsync(v => v.Id == dto.VenueId))
            {
                return ApiResponse<EventDto>.BadRequest($"Venue with id {dto.VenueId} does not exist.");

            }

            _mapper.Map(dto, existing);
            existing.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var updated = await _context.Events
            .AsNoTracking()
            .Where(e => e.Id == id)
            .ProjectTo<EventDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

            return ApiResponse<EventDto>.Ok(updated!, "Event updated succesfully.");

        }
        public async Task<ApiResponse<bool>> DeleteAsync(Guid id, string userId)
        {
            var existing = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == id);

            if (existing is null)
                return ApiResponse<bool>.NotFound($"Event with id {id} not found");

            if (existing.OrganizerId != userId)
                return ApiResponse<bool>.Forbidden("sorry,you can only delete your own events.");

            var hasTickets = await _context.Tickets.AnyAsync(t => t.TicketType!.EventId == id);
            if (hasTickets)
                return ApiResponse<bool>.Conflict("This event has sold tickets and cannot be deleted. Cancel it instead.");

            _context.Events.Remove(existing);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "Event deleted successfully.");
        }

        public async Task<ApiResponse<EventDto>> PublishAsync(Guid id, string userId)
        {
            var existing = await _context.Events.FirstOrDefaultAsync(e => e.Id == id);
            if (existing is null)


                return ApiResponse<EventDto>.NotFound($"Event with id {id} not found.");

            if (existing.OrganizerId != userId)
                return ApiResponse<EventDto>.Forbidden("sorry, you can only publish your own events");

            if (existing.Status != EventStatus.Draft)
                return ApiResponse<EventDto>.BadRequest($"Only draft events can be published. this event is {existing.Status}");

            if (existing.StartsAt <= DateTime.UtcNow)
                return ApiResponse<EventDto>.BadRequest("sorry, you cannot publish an event that has already started.");

            if (!await _context.TicketTypes.AnyAsync(t => t.EventId == id))
                return ApiResponse<EventDto>.BadRequest("Add at least one ticket type before publishing.");

            existing.Status = EventStatus.Published;
            existing.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var published = await _context.Events
            .AsNoTracking()
            .Where(e => e.Id == id)
            .ProjectTo<EventDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

            return ApiResponse<EventDto>.Ok(published!, "Event published successfully.");

        }

        public async Task<ApiResponse<EventDto>> CancelAsync(Guid id, string userId)
        {
            var existing = await _context.Events.FirstOrDefaultAsync(e => e.Id == id);
            if (existing is null)

                return ApiResponse<EventDto>.NotFound($"Event with id {id} not found.");

            if (existing.OrganizerId != userId)
                return ApiResponse<EventDto>.Forbidden("Sorry, you can only cancel your own events");

            if (existing.Status == EventStatus.Cancelled || existing.Status == EventStatus.Completed)
                return ApiResponse<EventDto>.BadRequest($"A {existing.Status} event cannot be cancelled.");

            existing.Status = EventStatus.Cancelled;
            existing.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            var cancelled = await _context.Events
            .AsNoTracking()
            .Where(e => e.Id == id)
            .ProjectTo<EventDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

            return ApiResponse<EventDto>.Ok(cancelled!, "Event cancelled successfully.");
        }
    }
}