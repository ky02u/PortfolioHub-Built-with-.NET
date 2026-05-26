using System.Net.Http.Json;
using PortfolioHub.Client.Models;

namespace PortfolioHub.Client.Services
{
    public class ProjectService
    {
        private readonly HttpClient _httpClient;

        public ProjectService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Project>> GetProjectsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Project>>("api/projects")
                   ?? new List<Project>();
        }
    }
}