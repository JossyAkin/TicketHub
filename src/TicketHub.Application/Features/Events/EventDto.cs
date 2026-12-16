using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

using TicketHub.Domain.Enums;

namespace TicketHub.Application.Features.Events
{
    public record EventDto(Guid Id,
     string Title,
      string? Description,
       DateTime StartsAt,
        DateTime EndsAt,
        EventStatus Status,
        Guid CategoryId,
        string CategoryName,
        Guid VenueId,
        string VenueName,
        string VenueCity,
        string OrganizerId,
        DateTime CreatedAt

    );

    public record CreateEventDto
    {
        [Required, MaxLength(200)]
        public string Title { get; init ; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; init; }

        [Required]

        public DateTime StartsAt {get; init;}

        [Required]
        public DateTime EndsAt { get; init; }

        [Required]
        public Guid CategoryId { get; init; }

        [Required]
        public Guid VenueId { get; init; }
    }

    public record UpdateEventDto
    {
        [Required, MaxLength(200)]
        public string Title { get; init; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; init; }

        [Required]
        public DateTime StartsAt { get; init; }

        [Required]
        public DateTime EndsAt { get; init; }

        [Required]
        public Guid CategoryId { get; init; }

        [Required]
        public Guid VenueId { get; init; }
    }
}