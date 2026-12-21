using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using TicketHub.Application.Common.Models;
using TicketHub.Application.Features.Events;
using TicketHub.Domain.Constants;

namespace TicketHub.Api.Controllers
{
    [Route("api/events")]
    public class EventsController : BaseController
    {
        private readonly IEventService _eventService;

        public EventsController( IEventService eventService)
        {
            _eventService = eventService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<EventDto>>), StatusCodes.Status200OK)]

        public async Task<ActionResult<ApiResponse<List<EventDto>>>> GetAllAsync()
        {
            return Result(await _eventService.GetAllAsync());
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<EventDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<EventDto>), StatusCodes.Status404NotFound)]

        public async Task<ActionResult<ApiResponse<EventDto>>> GetById(Guid id)
        {
            return Result(await _eventService.GetByIdAsync(id));
        }
        
        [Authorize(Roles = Roles.Organizer)]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<EventDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<EventDto>), StatusCodes.Status400BadRequest)]

        public async Task<ActionResult<ApiResponse<EventDto>>> Create( CreateEventDto dto)
        {
            return Result(await _eventService.CreateAsync(dto, CurrentUserId));
        }

        [Authorize(Roles = Roles.Organizer)]
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<EventDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<EventDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<EventDto>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<EventDto>), StatusCodes.Status404NotFound)]

        public async Task<ActionResult<ApiResponse<EventDto>>> Update( Guid id, UpdateEventDto dto)
        {
            return Result(await _eventService.UpdateAsync(id, dto, CurrentUserId));
        }

        [Authorize(Roles = Roles.Organizer)]
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id)
        {
            return Result(await _eventService.DeleteAsync(id, CurrentUserId));
        }

        [Authorize(Roles = Roles.Organizer)]
        [HttpPost("{id:guid}/publish")]
        [Authorize(Roles = Roles.Organizer)]
        [ProducesResponseType(typeof(ApiResponse<EventDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<EventDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<EventDto>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<EventDto>), StatusCodes.Status404NotFound)]

        public async Task<ActionResult<ApiResponse<EventDto>>> Publish(Guid id)
        {
            return Result(await _eventService.PublishAsync(id, CurrentUserId));
        }

        [Authorize(Roles = Roles.Organizer)]
        [HttpPost("{id:guid}/cancel")]
        [ProducesResponseType(typeof(ApiResponse<EventDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<EventDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<EventDto>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<EventDto>), StatusCodes.Status404NotFound)]

        public async Task<ActionResult<ApiResponse<EventDto>>> Cancel(Guid id)
        {
            return Result(await _eventService.CancelAsync(id, CurrentUserId));
        }
    }
}