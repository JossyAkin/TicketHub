using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using TicketHub.Domain.Entities;

namespace TicketHub.Application.Features.Venues
{
    public class VenueProfile : Profile
    {
        public VenueProfile()
        {
            CreateMap<Venue, VenueDto>();
            CreateMap<CreateVenueDto, Venue>();
            CreateMap<UpdateVenueDto, Venue>();
        }
    }
}