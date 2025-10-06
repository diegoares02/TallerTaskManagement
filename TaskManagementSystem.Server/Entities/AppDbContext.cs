using Microsoft.EntityFrameworkCore;

namespace TaskManagementSystem.Server.Entities
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Entities.Task> Tasks { get; set; }
    }
}
