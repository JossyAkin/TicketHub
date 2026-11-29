using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using TicketHub.Application.Common.Interfaces;
using TicketHub.Infrastructure.Persistence;

namespace TicketHub.Infrastructure
{
    public  static class  DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured");
            services.AddDbContext<TicketHubDbContext>(options =>
            options.UseSqlServer(connectionString));

            services.AddScoped<IApplicationDbContext>(provider =>
           provider.GetRequiredService<TicketHubDbContext>());

            return services;
        }
    }
}