using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using TicketHub.Application.Features.Categories;
using TicketHub.Application.Features.Venues;
namespace TicketHub.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAutoMapper(
                cfg => cfg.LicenseKey = configuration["AutoMapper:LicenseKey"],
                typeof(DependencyInjection).Assembly);

            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IVenueService, VenueService>();

            return services;
            
        }
    }
}