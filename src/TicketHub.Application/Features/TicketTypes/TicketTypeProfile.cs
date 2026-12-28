using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using AutoMapper;

using TicketHub.Domain.Entities;

namespace TicketHub.Application.Features.TicketTypes
{
    public class TicketTypeProfile : Profile
    {
        public TicketTypeProfile()
        {
           CreateMap<TicketType, TicketTypeDto>()
           .ForCtorParam(nameof(TicketTypeDto.QuantityRemaining),
                    opt => opt.MapFrom(src => src.QuantityAvailable - src.QuantitySold));

            CreateMap<CreateTicketTypeDto, TicketType>();
            CreateMap<UpdateTicketTypeDto, TicketType>();
        }
    }
    
}