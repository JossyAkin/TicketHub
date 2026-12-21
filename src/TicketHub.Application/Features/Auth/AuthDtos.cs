using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace TicketHub.Application.Features.Auth
{
    public record RegisterDto
    {
        [Required, MaxLength(100)]
        public string FirstName {get; init;} = string.Empty;

        [Required, MaxLength(100)]
        public string LastName {get; init;} = string.Empty;

        [Required, EmailAddress, MaxLength(256)]
        public string Email {get; init;} = string.Empty;

        [Required, MinLength(6)]
        public string Password {get; init;} = string.Empty;

        [Required]
        public string Role {get; init;} = string.Empty;
    }

    public record LoginDto
    {
        [Required, EmailAddress]
        public string Email {get; init;} = string.Empty;

        [Required]
        public string Password {get; init;} = string.Empty;
    }

    public record UserDto(string Id, string FirstName, string LastName, string Email, string Role);
    public record AuthResponseDto(string Token, DateTime ExpiresAt, UserDto User);
}