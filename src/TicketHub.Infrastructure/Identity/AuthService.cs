using System;
using System.Collections.Generic;

using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

using TicketHub.Application.Common.Models;
using TicketHub.Application.Features.Auth;
using TicketHub.Domain.Constants;


namespace TicketHub.Infrastructure.Identity
{
    public class AuthService : IAuthService 
    {
        private static readonly string [] AllowedRoles = [Roles.Organizer, Roles.Attendee];
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly JwtSettings _jwtSettings;

        public AuthService(UserManager<ApplicationUser> userManager, IOptions<JwtSettings> jwtOptions)
        {
            _userManager = userManager;
            _jwtSettings = jwtOptions.Value;
        }

        public async Task<ApiResponse<UserDto>> RegisterAsync(RegisterDto dto)
        {
            if(!AllowedRoles.Contains(dto.Role))
                 return ApiResponse<UserDto>.BadRequest($"Role must be '{Roles.Organizer}' or '{Roles.Attendee}'");

            if(await _userManager.FindByEmailAsync(dto.Email) is not null)
              return ApiResponse<UserDto>.Conflict("An Account with this email already exists.");

            var user = new ApplicationUser
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                UserName = dto.Email
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e =>e.Description).ToList();
                return ApiResponse<UserDto>.BadRequest("Registration failed", errors);
            }

            await _userManager.AddToRoleAsync(user, dto.Role);

            var userDto = new UserDto(user.Id, user.FirstName, user.LastName, user.Email, dto.Role);
            return ApiResponse<UserDto>.Created( userDto, "Registration succesful");
        }

        public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if(user is null || !await _userManager.CheckPasswordAsync(user, dto.Password))
                return ApiResponse<AuthResponseDto>.Unauthorized("Invalid email or password.");
            
            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? string.Empty;

            var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.DurationInMinutes);

            var token = GenerateToken(user, role, expiresAt);

            var userDto = new UserDto(user.Id, user.FirstName, user.LastName, user.Email!, role);
            return ApiResponse<AuthResponseDto>.Ok(new AuthResponseDto(token, expiresAt, userDto), "Login succesful.");
        }

        public string GenerateToken(ApplicationUser user, string role, DateTime expiresAt)
        {
            var claims = new List<Claim>
            {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.GivenName, user.FirstName),
            new("role", role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));

            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = expiresAt,
                Issuer = _jwtSettings.Issuer,
                Audience = _jwtSettings.Audience,
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            };

            return new JsonWebTokenHandler().CreateToken(descriptor);

        }
    }
}