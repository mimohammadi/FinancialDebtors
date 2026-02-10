using Domain.Entities.Debtors;
using Domain.Entities.Debtors.WarnedDebtors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations.Debtors
{
    public class WarnedDebtorEfConfig : IEntityTypeConfiguration<WarnedDebtor>
    {
        public void Configure(EntityTypeBuilder<WarnedDebtor> builder)
        {
            builder.Property(a => a.Level).IsRequired();
            builder.Property(a => a.Debt).IsRequired();
            builder.Property(a => a.DebtorId).IsRequired();
            builder.Property(a => a.Title).IsRequired().HasMaxLength(500);
            builder.Property(a => a.Description).IsRequired().HasMaxLength(2000);

            builder.HasOne(x => x.Debtor)
               .WithMany(x => x.WarnedDebtors)
               .HasForeignKey(x => x.DebtorId)
               .OnDelete(DeleteBehavior.NoAction);

            builder.HasQueryFilter(a => a.IsDeleted == false);
        }
    }
}
