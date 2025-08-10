using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagment.Domain.Aggregates.DeveloperAggregate;

namespace TaskManagment.Infrastructure.EntiteConfigurations
{
    public class DeveloperEntityConfigration : IEntityTypeConfiguration<Developer>
    {
        public void Configure(EntityTypeBuilder<Developer> developerConfiguration)
        {
            developerConfiguration.ToTable("developers");

            developerConfiguration.HasKey(d => d.Id);

            developerConfiguration.Property(d => d.FirstName).HasMaxLength(255);

            developerConfiguration.Property(d => d.LastName).HasMaxLength(255);

            developerConfiguration.Property(d => d.Email).HasMaxLength(255);

            developerConfiguration.OwnsOne(d => d.Address);

        }
    }
}
