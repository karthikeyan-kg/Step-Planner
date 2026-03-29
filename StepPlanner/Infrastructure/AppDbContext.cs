using Microsoft.EntityFrameworkCore;
using StepPlanner.Entity;

namespace StepPlanner.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public DbSet<Plan> Plans { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Plan>().OwnsMany(p => p.Steps, b =>
            {
                b.OwnsOne(s => s.EstimatedTime);
            });
        }
    }
}
