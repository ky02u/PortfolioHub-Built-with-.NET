using System.Net.Http.Json;
using PortfolioHub.Client.Models;

namespace PortfolioHub.Client.Services
{
    public class SkillService
    {
        private readonly HttpClient _httpClient;

        public SkillService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Skill>> GetSkillsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Skill>>("api/skills")
                   ?? new List<Skill>();
        }
    }
}