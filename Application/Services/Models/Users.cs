
using Microsoft.AspNetCore.Identity;

namespace Application.Services.Models
{
    public class Users : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
