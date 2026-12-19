
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SavingTracker.Data.Models;

namespace SavingTracker.Data.Context
{
    public class ReturnDepositConfiguration : IEntityTypeConfiguration<ReturnDeposit>
    {
        public void Configure(EntityTypeBuilder<ReturnDeposit> builder)
        {
            builder.ToTable(nameof(ReturnDeposit));

            //Key
            builder.HasKey(rd => rd.Id);

            //Properties
            builder.Property(rd => rd.SavingsPlanId)
                .IsRequired();

            builder.Property(rd => rd.Date)
                .IsRequired();

            builder.Property(rd => rd.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(rd => rd.Note)
                .IsRequired(false)
                .HasMaxLength(500);

            //Relationships
            builder.HasOne(rd => rd.SavingsPlan)
                .WithMany()
                .HasForeignKey(rd => rd.SavingsPlanId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
