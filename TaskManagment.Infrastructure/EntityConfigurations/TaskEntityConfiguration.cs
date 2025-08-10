using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using TaskManagment.Domain.Aggregates.DeveloperAggregate;
using TaskManagment.Domain.Aggregates.ProjectAggregate;

namespace TaskManagment.Infrastructure.EntityConfigurations
{
    public class TaskEntityConfiguration : IEntityTypeConfiguration<Tasks>
    {
        public void Configure(EntityTypeBuilder<Tasks> taskConfiguration)
        {
            taskConfiguration.ToTable("tasks");

            taskConfiguration.HasKey(s => s.Id);

            taskConfiguration.Property(s => s.TaskTitle).HasMaxLength(255);

            taskConfiguration.Property(s => s.TaskDescription).HasMaxLength(255);

            taskConfiguration.Property(s => s.TaskDuration).HasMaxLength(255);

            taskConfiguration.HasOne(s=>s.Sprint)
                .WithMany(s=>s._tasks)
                .HasForeignKey(s=>s.SprintId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    } 
}
