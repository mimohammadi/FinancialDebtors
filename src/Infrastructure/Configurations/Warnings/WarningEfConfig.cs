using Domain.Entities.Warnings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configurations.Warnings
{
    public class WarningEfConfig : IEntityTypeConfiguration<Warning>
    {
        public void Configure(EntityTypeBuilder<Warning> builder)
        {
            builder.Property(a => a.Level).IsRequired();
            builder.Property(a => a.Title).IsRequired().HasMaxLength(500);
            builder.Property(a => a.Description).IsRequired().HasMaxLength(2000);
            builder.Property(a => a.SendDateTime).IsRequired();

            builder.HasIndex(w => w.Level)
                    .IsUnique();
            builder.HasQueryFilter(a => a.IsDeleted == false);
        }
    }
}
