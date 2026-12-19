
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SavingTracker.Data.Models;

namespace SavingTracker.Data.Context
{
    public class WithdrawalConfiguration : IEntityTypeConfiguration<Withdrawal>
    {
        public void Configure(EntityTypeBuilder<Withdrawal> builder)
        {
            builder.ToTable(nameof(Withdrawal));

            //Key
            builder.HasKey(w => w.Id);

            //Properties
            builder.Property(w => w.SavingsPlanId)
                .IsRequired();

            builder.Property(w => w.Date)
                .IsRequired();

            builder.Property(w => w.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(w => w.Note)
                .IsRequired(false)
                .HasMaxLength(500);

            //Relationships
            builder.HasOne(w => w.SavingsPlan)
                .WithMany()
                .HasForeignKey(w => w.SavingsPlanId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(w => w.CardExpenses)
                .WithOne(ce => ce.Withdrawal)
                .HasForeignKey(ce => ce.WithdrawalId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
