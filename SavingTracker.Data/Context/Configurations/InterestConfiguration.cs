
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SavingTracker.Data.Models;

namespace SavingTracker.Data.Context
{
    public class InterestConfiguration : IEntityTypeConfiguration<Interest>
    {
        public void Configure(EntityTypeBuilder<Interest> builder)
        {
            builder.ToTable(nameof(Interest));

            //Key
            builder.HasKey(i => i.Id);

            //Properties
            builder.Property(i => i.SavingsPlanId)
                .IsRequired();

            builder.Property(i => i.Date)
                .IsRequired();

            builder.Property(i => i.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(i => i.Note)
                .IsRequired(false)
                .HasMaxLength(500);

            builder.Property(i => i.Bank)
                .IsRequired(false)
                .HasMaxLength(100);

            //Relationships
            builder.HasOne(i => i.SavingsPlan)
                .WithMany()
                .HasForeignKey(i => i.SavingsPlanId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
