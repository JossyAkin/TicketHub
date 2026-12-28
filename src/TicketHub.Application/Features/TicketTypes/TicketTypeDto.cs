using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace TicketHub.Application.Features.TicketTypes
{

    public record TicketTypeDto(
       Guid Id,
       Guid EventId,
       string Name,
       decimal Price,
       int QuantityAvailable,
       int QuantitySold,
       int QuantityRemaining);

       public record CreateTicketTypeDto{ 

        [Required, MaxLength(100)]
        public string Name { get; init; } = string.Empty;

        [Range(0, 10_000_000)]            // 0 = free ticket
        public decimal Price { get; init; }

        [Range(1, 1_000_000)]
        public int QuantityAvailable { get; init; }
       }

        public record UpdateTicketTypeDto
        {
            [Required, MaxLength(100)]
            public string Name { get; init; } = string.Empty;

            [Range(0, 10_000_000)]
            public decimal Price { get; init; }

            [Range(1, 1_000_000)]
            public int QuantityAvailable { get; init; }
        }
    }
