using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Interfaces.Services;
using Application.Services.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<Users> _userManager;
        private readonly IConfiguration _configuration;

        public AuthService(UserManager<Users> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }

        public async Task<RegisterResponse> RegisterAsync(string name, string email, string password, bool isActive)
        {
            var existedUser = await _userManager.FindByEmailAsync(email);
            if (existedUser != null) throw new Exception("El correo ya está en uso.");

            var newUser = new Users
            {
                Email = email,
                FullName = name,
                UserName = email,
            };

            var result = await _userManager.CreateAsync(newUser, password);
            
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                
                throw new Exception($"Error al registrar: {errors}");
            }

            return new RegisterResponse
            {
                Message = "Usuario registrado con exito.",
            };
        }

        public async Task<string> LoginAsync(string email, string password, bool rememberMe)
        {
            var user = await _userManager.FindByEmailAsync(email)!;
            if (user == null) throw new Exception("Usuario no encontrado.");

            var result = await _userManager.CheckPasswordAsync(user, password);
            if (!result) throw new Exception("Contraseña incorrecta.");

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Name, user.FullName ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: rememberMe ? DateTime.Now.AddDays(30) : DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public Task<bool> SignOutAsync()
        {
            return Task.FromResult(true);
        }
    }
}
