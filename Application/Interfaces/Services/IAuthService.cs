using Application.Services.Models;

namespace Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<RegisterResponse> RegisterAsync(string name, string email, string password, bool isActive);
        Task<string> LoginAsync(string email, string password, bool rememberMe);
        Task<bool> SignOutAsync();
    }
}
