using Planalto.Models;

namespace Planalto.Services
{
    public class AuthService : IAuthService
    {
        private readonly IDatabase _database;
        private User _currentUser;

        public AuthService(IDatabase database)
        {
            _database = database;
        }

        public bool IsAuthenticated => _currentUser != null;

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                var user = await _database.GetUserAsync(request.Username, request.Password);
                
                if (user != null)
                {
                    _currentUser = user;
                    await SecureStorage.SetAsync("user_id", user.Id.ToString());
                    await SecureStorage.SetAsync("username", user.Username);
                    
                    return new LoginResponse
                    {
                        Success = true,
                        Message = "Login realizado com sucesso",
                        Token = Guid.NewGuid().ToString(),
                        User = user
                    };
                }

                return new LoginResponse
                {
                    Success = false,
                    Message = "Usuário ou senha inválidos"
                };
            }
            catch (Exception ex)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = $"Erro ao fazer login: {ex.Message}"
                };
            }
        }

        public async Task LogoutAsync()
        {
            _currentUser = null;
            SecureStorage.Remove("user_id");
            SecureStorage.Remove("username");
            await Task.CompletedTask;
        }

        public async Task<User> GetCurrentUserAsync()
        {
            if (_currentUser != null)
                return _currentUser;

            var userId = await SecureStorage.GetAsync("user_id");
            if (!string.IsNullOrEmpty(userId))
            {
                // Recuperar usuário do banco se necessário
                return _currentUser;
            }

            return null;
        }
    }
}
