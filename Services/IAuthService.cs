using Planalto.Models;

namespace Planalto.Services
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task LogoutAsync();
        Task<User> GetCurrentUserAsync();
        bool IsAuthenticated { get; }
    }
}
