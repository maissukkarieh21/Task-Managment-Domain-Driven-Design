using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Infrastructure.EntityConfigurations
{
    public class ProjectEntityConfigration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> projectConfiguration)
        {
            projectConfiguration.ToTable("projects");

            projectConfiguration.HasKey(p => p.Id);

            projectConfiguration.Property(p => p.ProjectName).HasMaxLength(255);

            projectConfiguration.Property(p => p.ProjectDescription).HasMaxLength(255);

        }
    }
}
