using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

using TicketHub.Domain.Constants;

namespace TicketHub.Infrastructure.Identity
{
    public  static class IdentitySeeder
    {
       public static async Task SeedRolesAsync(IServiceProvider services)
        {
           using var scope = services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            string [] roles = [Roles.Organizer, Roles.Attendee];

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        } 
    }
}