using Microsoft.EntityFrameworkCore;
using TaskManagment.Domain.Aggregates.DeveloperAggregate;
using TaskManagment.Domain.Aggregates.ProjectAggregate;
using TaskManagment.Infrastructure.EntiteConfigurations;
using TaskManagment.Infrastructure.EntityConfigurations;

namespace TaskManagment.Infrastructure.DataAccess
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}

        public DbSet<Project> Projects { get; set; }
        public DbSet<Developer> Developers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("TaskManagmentSystem");
            modelBuilder.ApplyConfiguration(new ProjectEntityConfigration());
            modelBuilder.ApplyConfiguration(new SprintEntityConfiguration());
            modelBuilder.ApplyConfiguration(new TaskEntityConfiguration());
            modelBuilder.ApplyConfiguration(new DeveloperEntityConfigration());
        }
    }
}
