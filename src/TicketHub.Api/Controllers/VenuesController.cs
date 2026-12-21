using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using TicketHub.Application.Common.Models;
using TicketHub.Application.Features.Venues;
using TicketHub.Domain.Constants;

namespace TicketHub.Api.Controllers
{
    [Route("api/venues")]
    public class VenuesController : BaseController
    {
        private readonly IVenueService _venueService;

        public VenuesController(IVenueService venueService)
        {
            _venueService = venueService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<VenueDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<VenueDto>>>> GetAll()
        {
            return Result(await _venueService.GetAllAsync());
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<VenueDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<VenueDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<VenueDto>>> GetById(Guid id)
        {
            return Result(await _venueService.GetByIdAsync(id));
        }

        [HttpPost]
        [Authorize(Roles = Roles.Organizer)]
        [ProducesResponseType(typeof(ApiResponse<VenueDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<VenueDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<VenueDto>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<VenueDto>>> Create(CreateVenueDto dto)
        {
            return Result(await _venueService.CreateAsync(dto));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = Roles.Organizer)]
        [ProducesResponseType(typeof(ApiResponse<VenueDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<VenueDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<VenueDto>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<VenueDto>), StatusCodes.Status409Conflict)]

        public async Task<ActionResult<ApiResponse<VenueDto>>> Update(Guid id, UpdateVenueDto dto)
        {
            return Result(await _venueService.UpdateAsync(id, dto));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = Roles.Organizer)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id)
        {
            return Result(await _venueService.DeleteAsync(id));
        }   
    }
}