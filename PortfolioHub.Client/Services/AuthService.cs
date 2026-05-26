using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace PortfolioHub.Client.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        private readonly UserSessionService _session;

        public string Token { get; private set; } = string.Empty;

        public AuthService(
            HttpClient httpClient,
            UserSessionService session)
        {
            _httpClient = httpClient;

            _session = session;
        }

        public async Task<bool> Register(
            string email,
            string password)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/auth/register",
                new
                {
                    Email = email,
                    Password = password
                });

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> Login(
            string email,
            string password)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/auth/login",
                new
                {
                    Email = email,
                    Password = password
                });

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            var result =
                await response.Content.ReadFromJsonAsync<TokenResponse>();

            Token = result?.Token ?? string.Empty;

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    Token);

            _session.Email = email;

            _session.Role = "User";

            _session.IsLoggedIn = true;

            return true;
        }

        public void Logout()
        {
            Token = string.Empty;

            _httpClient.DefaultRequestHeaders.Authorization = null;

            _session.Logout();
        }

        public class TokenResponse
        {
            public string Token { get; set; } = string.Empty;
        }
    }
}