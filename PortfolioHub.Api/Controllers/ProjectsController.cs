using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PortfolioHub.Api.Data;
using PortfolioHub.Api.Models;
using System.Diagnostics;

namespace PortfolioHub.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly PortfolioHubContext _context;

        private readonly IMemoryCache _cache;

        public ProjectsController(
            PortfolioHubContext context,
            IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        [HttpGet]
        public async Task<IActionResult> GetProjects()
        {
            var stopwatch = Stopwatch.StartNew();

            if (!_cache.TryGetValue(
                "projects_cache",
                out List<Project>? projects))
            {
                Console.WriteLine("Loading from database");

                projects = await _context.Projects
                    .AsNoTracking()
                    .ToListAsync();

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));

                _cache.Set(
                    "projects_cache",
                    projects,
                    cacheOptions);
            }
            else
            {
                Console.WriteLine("Loaded from cache");
            }

            stopwatch.Stop();

            Console.WriteLine(
                $"Request completed in {stopwatch.ElapsedMilliseconds} ms");

            return Ok(projects);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddProject(Project project)
        {
            _context.Projects.Add(project);

            await _context.SaveChangesAsync();

            _cache.Remove("projects_cache");

            return Ok(project);
        }
    }
}