using Domain.Entities.Debtors;
using Domain.Entities.LastDebtors;
using Domain.Entities.Warnings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configurations.LastDebtors
{
    internal class LastDebtorEfConfig : IEntityTypeConfiguration<LastDebtor>
    {
        public void Configure(EntityTypeBuilder<LastDebtor> builder)
        {

            builder.Property(a => a.FullName).IsRequired().HasMaxLength(500);
            builder.Property(a => a.MobileNumber).IsRequired().HasMaxLength(11);
            builder.Property(a => a.Debt).IsRequired();
            builder.HasQueryFilter(a => a.IsDeleted == false);
        }
    }
}
