using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TicketHub.Application.Common.Models;
using TicketHub.Application.Features.Venues;
using AutoMapper;
using TicketHub.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using AutoMapper.QueryableExtensions;
using TicketHub.Domain.Entities;

namespace TicketHub.Application.Features.Venues
{
    public class VenueService : IVenueService
    {

        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public VenueService(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<ApiResponse<List<VenueDto>>> GetAllAsync()
        {
            var venues = await _context.Venues
            .AsNoTracking()
            .OrderBy(v =>v.Name)
            .ProjectTo<VenueDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

            return ApiResponse<List<VenueDto>>.Ok(venues, "Venues retrieved successfully.");
        }

        public async Task<ApiResponse<VenueDto>> GetByIdAsync(Guid id)
        {
            var venue = await _context.Venues
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

            if(venue is null)
            {
                return ApiResponse<VenueDto>.NotFound($"Venue with id {id} not found");
            }

            return ApiResponse<VenueDto>.Ok(_mapper.Map<VenueDto>(venue) ,"Venue retrieved Successfully");
 
        }

        public async Task<ApiResponse<VenueDto>> CreateAsync(CreateVenueDto dto)
        {
            var nameTaken = await _context.Venues.
           AnyAsync(c => c.Name == dto.Name && c.City == dto.City);
            if (nameTaken)
            {
                return ApiResponse<VenueDto>.Conflict($"A Venue named '{dto.Name}' already exists in '{dto.City}.'");
            }
            
            var venue = _mapper.Map<Venue>(dto);

             _context.Venues.Add(venue);

            await _context.SaveChangesAsync();

            return ApiResponse<VenueDto>.Created(_mapper.Map<VenueDto>(venue), "Venue added Successfully");
        }

        public async Task<ApiResponse<VenueDto>> UpdateAsync(Guid id, UpdateVenueDto dto)
        {
            var venue = await _context.Venues
           .FirstOrDefaultAsync(c => c.Id == id);

            if (venue is null)
            {
                return ApiResponse<VenueDto>.NotFound($"Venue with id {id} not found");
            }

            var nameExists = await _context.Venues
            .AnyAsync(c => c.Name == dto.Name && c.City == dto.City && c.Id != id);

            if (nameExists)
                return ApiResponse<VenueDto>.Conflict($"A Venue with  '{dto.Name}' already exists in '{dto.City}'.");

            _mapper.Map(dto, venue);
            venue.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return ApiResponse<VenueDto>.Ok(_mapper.Map<VenueDto>(venue), "venue updated successfully.");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(Guid id)
        {
            var venue = await _context.Venues
            .FirstOrDefaultAsync(c => c.Id == id);

            if (venue is null)
            {
                return ApiResponse<bool>.NotFound($"Venue with id {id} not found");
            }

            var hasEvent = await _context.Events.AnyAsync(e => e.VenueId == id);
            if (hasEvent)
                return ApiResponse<bool>.Conflict("sorry, you cannot delete a venue that has events");

            _context.Venues.Remove(venue);

            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "venue deleted successfully.");

        }
    }
}