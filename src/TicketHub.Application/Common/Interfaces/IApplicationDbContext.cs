using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TicketHub.Domain.Entities;

namespace TicketHub.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {

        DbSet<Category> Categories { get; }
        DbSet<Venue> Venues { get; }
        DbSet<Event> Events { get; }
        DbSet<TicketType> TicketTypes { get; }
        DbSet<Ticket> Tickets { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}