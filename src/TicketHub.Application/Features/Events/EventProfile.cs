using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using AutoMapper;

using TicketHub.Domain.Entities;

namespace TicketHub.Application.Features.Events
{
    public class EventProfile :Profile
    {
        public EventProfile()
        {
            CreateMap<Event, EventDto>();
            CreateMap<CreateEventDto, Event>();
            CreateMap<UpdateEventDto, Event>();
        }
    }
}