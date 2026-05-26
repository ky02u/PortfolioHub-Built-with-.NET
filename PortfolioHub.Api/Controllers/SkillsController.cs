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
    public class SkillsController : ControllerBase
    {
        private readonly PortfolioHubContext _context;

        private readonly IMemoryCache _cache;

        public SkillsController(
            PortfolioHubContext context,
            IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        [HttpGet]
        public async Task<IActionResult> GetSkills()
        {
            var stopwatch = Stopwatch.StartNew();

            if (!_cache.TryGetValue(
                "skills_cache",
                out List<Skill>? skills))
            {
                Console.WriteLine("Loading from database");

                skills = await _context.Skills
                    .AsNoTracking()
                    .ToListAsync();

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));

                _cache.Set(
                    "skills_cache",
                    skills,
                    cacheOptions);
            }
            else
            {
                Console.WriteLine("Loaded from cache");
            }

            stopwatch.Stop();

            Console.WriteLine(
                $"Request completed in {stopwatch.ElapsedMilliseconds} ms");

            return Ok(skills);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddSkill(Skill skill)
        {
            _context.Skills.Add(skill);

            await _context.SaveChangesAsync();

            _cache.Remove("skills_cache");

            return Ok(skill);
        }
    }
}