using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Infrastructure.EntityConfigurations
{
    public class SprintEntityConfiguration : IEntityTypeConfiguration<Sprint>
    {
        public void Configure(EntityTypeBuilder<Sprint> sprintConfiguration)
        {
            sprintConfiguration.ToTable("sprints");

            sprintConfiguration.HasKey(s => s.Id);

            sprintConfiguration.Property(s => s.SprintTitle).HasMaxLength(255);

            sprintConfiguration.Property(s => s.SprintDescription).HasMaxLength(255);

            sprintConfiguration.HasOne(s => s._projects).WithMany(s => s.Sprints)
                .HasForeignKey(s=>s.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
