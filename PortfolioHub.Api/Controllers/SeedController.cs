using Microsoft.AspNetCore.Mvc;
using PortfolioHub.Api.Data;
using PortfolioHub.Api.Models;

namespace PortfolioHub.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeedController : ControllerBase
    {
        private readonly PortfolioHubContext _context;

        public SeedController(PortfolioHubContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Seed()
        {
            if (_context.PortfolioUsers.Any())
            {
                return BadRequest("Sample data already exists.");
            }

            var user = new PortfolioUser
            {
                Name = "Daniel Ortiz",

                Bio = "Backend and full-stack developer focused on ASP.NET Core, Blazor, APIs, and secure software development.",

                ProfileImageUrl = "https://github.com/ky02u.png",

                Projects = new List<Project>
                {
                    new Project
                    {
                        Title = "Simple-Logistics-Management-API",

                        Description = "Logistics management API developed with ASP.NET Core and C#.",

                        GitHubUrl = "https://github.com/ky02u/Simple-Logistics-Management-API"
                    },

                    new Project
                    {
                        Title = "Simple-SafeVault-Security-System",

                        Description = "Secure vault system implementing authentication, authorization, and secure coding practices.",

                        GitHubUrl = "https://github.com/ky02u/Simple-SafeVault-Security-System-"
                    },

                    new Project
                    {
                        Title = "InventoryHub",

                        Description = "Full-stack inventory management application built with Blazor WebAssembly and ASP.NET Core API.",

                        GitHubUrl = "https://github.com/ky02u/InventoryHub"
                    },

                    new Project
                    {
                        Title = "UserManagementAPI",

                        Description = "RESTful API for user management with middleware and Swagger integration.",

                        GitHubUrl = "https://github.com/ky02u/UserManagementAPI"
                    },

                    new Project
                    {
                        Title = "EventEase-with-Blazor",

                        Description = "Basic event management application created with Blazor.",

                        GitHubUrl = "https://github.com/ky02u/EventEase-with-Blazor"
                    }
                },

                Skills = new List<Skill>
                {
                    new Skill
                    {
                        Name = "C#",
                        Level = "Intermediate"
                    },

                    new Skill
                    {
                        Name = "ASP.NET Core",
                        Level = "Intermediate"
                    },

                    new Skill
                    {
                        Name = "Blazor",
                        Level = "Intermediate"
                    },

                    new Skill
                    {
                        Name = "Entity Framework Core",
                        Level = "Intermediate"
                    },

                    new Skill
                    {
                        Name = "SQL",
                        Level = "Intermediate"
                    },

                    new Skill
                    {
                        Name = "Git & GitHub",
                        Level = "Intermediate"
                    }
                }
            };

            _context.PortfolioUsers.Add(user);

            _context.SaveChanges();

            return Ok("Sample portfolio data inserted successfully.");
        }
    }
}