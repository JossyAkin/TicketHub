using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace TicketHub.Application.Features.Venues
{
    public record VenueDto(Guid Id, string Name, string City, string Address, int Capacity);
    public record CreateVenueDto
    {
        [Required, MaxLength(200)]
        public string Name {get;  init;} = string.Empty;

        [Required, MaxLength(300)]
        public string Address {get; init;} = string.Empty;

        [Required, MaxLength(100)]
        public string City {get; init;} = string.Empty;

        [Range(1, 1_000_000)]
        public int Capacity {get; init;}
    }

    public record UpdateVenueDto
    {

        [Required, MaxLength(200)]
        public string Name { get; init; } = string.Empty;

        [Required, MaxLength(300)]
        public string Address { get; init; } = string.Empty;

        [Required, MaxLength(100)]
        public string City { get; init; } = string.Empty;

        [Range(1, 1_000_000)]
        public int Capacity { get; init; }
    }

}