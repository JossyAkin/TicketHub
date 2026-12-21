using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TicketHub.Domain.Common;

using System.ComponentModel.DataAnnotations;

namespace TicketHub.Application.Features.Categories
{
    public record CategoryDto(Guid Id, string Name, string? Description, DateTime CreatedAt);
    public record CreateCategoryDto
    {
        [Required, MaxLength(100)]
        public string Name { get; init; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; init; }
    }

    public record UpdateCategoryDto
    {
        [Required, MaxLength(100)]
        public string Name { get; init; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; init; }
    }
}