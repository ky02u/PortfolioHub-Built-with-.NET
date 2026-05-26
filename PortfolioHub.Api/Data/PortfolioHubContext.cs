using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PortfolioHub.Api.Models;

namespace PortfolioHub.Api.Data
{
    public class PortfolioHubContext : IdentityDbContext<ApplicationUser>
    {
        public PortfolioHubContext(DbContextOptions<PortfolioHubContext> options)
            : base(options)
        {
        }

        public DbSet<Project> Projects => Set<Project>();

        public DbSet<Skill> Skills => Set<Skill>();

        public DbSet<PortfolioUser> PortfolioUsers => Set<PortfolioUser>();
    }
}