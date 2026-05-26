namespace PortfolioHub.Client.Services
{
    public class UserSessionService
    {
        public string UserId { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public bool IsLoggedIn { get; set; }

        public string CurrentProject { get; set; } = string.Empty;

        public void Logout()
        {
            UserId = string.Empty;

            Email = string.Empty;

            Role = string.Empty;

            CurrentProject = string.Empty;

            IsLoggedIn = false;
        }
    }
}