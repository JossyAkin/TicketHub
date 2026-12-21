using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TicketHub.Application.Common.Interfaces;
using TicketHub.Domain.Entities;
using TicketHub.Infrastructure.Identity;


namespace TicketHub.Infrastructure.Persistence
{
    public class TicketHubDbContext : IdentityDbContext<ApplicationUser>,  IApplicationDbContext
    {
        public TicketHubDbContext(DbContextOptions<TicketHubDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Venue> Venues => Set<Venue>();
        public DbSet<Event> Events => Set<Event>();
        public DbSet<TicketType> TicketTypes => Set<TicketType>();
        public DbSet<Ticket> Tickets => Set<Ticket>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Loads every IEntityTypeConfiguration class in this project automatically
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TicketHubDbContext).Assembly);
        }
    }
}