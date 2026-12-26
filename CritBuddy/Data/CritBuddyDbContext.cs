using CritBuddy.Models.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CritBuddy.Data
{
    public class CritBuddyDbContext : IdentityDbContext
    {
        public CritBuddyDbContext(DbContextOptions<CritBuddyDbContext> options) : base(options)
        {
        }

        public DbSet<Critique> Critiques { get; set; }
    }
}