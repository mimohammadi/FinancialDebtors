using Domain.Entities.Debtors;
using Domain.Entities.LastDebtors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations.Debtors
{
    public class DebtorEfConfig : IEntityTypeConfiguration<Debtor>
    {
        public void Configure(EntityTypeBuilder<Debtor> builder)
        {
            builder.Property(a => a.FullName).IsRequired().HasMaxLength(500);
            builder.Property(a => a.MobileNumber).IsRequired().HasMaxLength(11);
            builder.Property(a => a.Debt).IsRequired();
            builder.Property(a => a.RowVersion).IsRequired();

            builder.HasMany(s => s.WarnedDebtors)
               .WithOne(d => d.Debtor)
               .HasForeignKey(d => d.DebtorId)
               .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(a => a.DebtorId)
                .WithOne(b => b.Debtor)
                .HasForeignKey<LastDebtor>(b => b.DebtorId);

            builder.HasQueryFilter(a => a.IsDeleted == false);
        }
    }
}
