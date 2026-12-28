using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using TicketHub.Application.Common.Interfaces;
using TicketHub.Application.Features.Auth;
using TicketHub.Application.Features.Events;
using TicketHub.Application.Features.TicketTypes;
using TicketHub.Infrastructure.Identity;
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

           services.AddIdentityCore<ApplicationUser>(options =>
           {
               options.User.RequireUniqueEmail = true;
               options.Password.RequireDigit = true;
               options.Password.RequireLowercase = true;
               options.Password.RequireUppercase = true;
               options.Password.RequireNonAlphanumeric = false;
           })
           .AddRoles<IdentityRole>()
           .AddEntityFrameworkStores<TicketHubDbContext>();

           services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
           services.AddScoped<IAuthService, AuthService>();
           services.AddScoped<IEventService, EventService>();
           services.AddScoped<ITicketTypeService, TicketTypeService>();

            return services;
        }
    }
}