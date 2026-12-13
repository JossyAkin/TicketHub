using TicketHub.Application;
using TicketHub.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using TicketHub.Application.Common.Models;
using TicketHub.Api.Middleware;
using TicketHub.Infrastructure.Identity;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication(builder.Configuration);

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState.Values
        .SelectMany(v =>v.Errors)
        .Select(e =>e.ErrorMessage)
        .ToList();

        var response = ApiResponse<object>.BadRequest("Validation failed", errors);
        return new BadRequestObjectResult(response);
    };
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();
await IdentitySeeder.SeedRolesAsync(app.Services);
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
