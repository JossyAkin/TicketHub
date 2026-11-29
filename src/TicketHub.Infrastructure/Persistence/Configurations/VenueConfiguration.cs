using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketHub.Domain.Entities;
using TicketHub.Domain.Enums;

namespace TicketHub.Infrastructure.Persistence.Configurations
{
    public class VenueConfiguration : IEntityTypeConfiguration<Venue>
    {
        public  void Configure(EntityTypeBuilder<Venue> builder)
        {
            builder.Property(v => v.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(v => v.Address)
                .IsRequired()
                .HasMaxLength(300);

            builder.Property(v => v.City)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(v => v.Capacity)
                .IsRequired();
        }
    }
}