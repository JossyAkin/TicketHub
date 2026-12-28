using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using TicketHub.Application.Common.Models;
using TicketHub.Application.Features.TicketTypes;
using TicketHub.Domain.Constants;

namespace TicketHub.Api.Controllers
{
    [Route("api/events/{eventId:guid}/ticket-types")]
    public class TicketTypesController : BaseController
    {
        private readonly ITicketTypeService _ticketTypeService;

        public TicketTypesController(ITicketTypeService ticketTypeService)
        {
            _ticketTypeService = ticketTypeService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<TicketTypeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<TicketTypeDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<List<TicketTypeDto>>>> GetByEvent(Guid eventId)
        {
             return Result(await _ticketTypeService.GetByEventAsync(eventId));
            
        }

        [HttpPost]
        [Authorize(Roles = Roles.Organizer)]
        [ProducesResponseType(typeof(ApiResponse<TicketTypeDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<TicketTypeDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<TicketTypeDto>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<TicketTypeDto>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<TicketTypeDto>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<TicketTypeDto>>> Create(Guid eventId, CreateTicketTypeDto dto)
        {
            return Result(await _ticketTypeService.CreateAsync(eventId, dto, CurrentUserId));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = Roles.Organizer)]
        [ProducesResponseType(typeof(ApiResponse<TicketTypeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<TicketTypeDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<TicketTypeDto>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<TicketTypeDto>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<TicketTypeDto>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<TicketTypeDto>>> Update(Guid eventId, Guid id, UpdateTicketTypeDto dto)
        {
            return Result(await _ticketTypeService.UpdateAsync(eventId, id, dto, CurrentUserId));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = Roles.Organizer)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid eventId, Guid id)
        {
            return Result(await _ticketTypeService.DeleteAsync(eventId, id, CurrentUserId));
        }
    }
}