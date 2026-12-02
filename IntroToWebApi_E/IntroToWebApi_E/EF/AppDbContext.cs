using Microsoft.EntityFrameworkCore;
using IntroToWebApi_E.Model;

namespace IntroToWebApi_E.EF
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> Profiles { get; set; }
    }
}
