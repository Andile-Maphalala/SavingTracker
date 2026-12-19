
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SavingTracker.Data.Models;

namespace SavingTracker.Data.Context
{
    public class CardExpenseConfiguration : IEntityTypeConfiguration<CardExpense>
    {
        public void Configure(EntityTypeBuilder<CardExpense> builder)
        {
            builder.ToTable(nameof(CardExpense));

            //Key
            builder.HasKey(ce => ce.Id);

            //Properties
            builder.Property(ce => ce.SavingsPlanId)
                .IsRequired();

            builder.Property(ce => ce.WithdrawalId)
                .IsRequired(false);

            builder.Property(ce => ce.ExpenseCategoryId)
                .IsRequired();

            builder.Property(ce => ce.Date)
                .IsRequired();

            builder.Property(ce => ce.Description)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(ce => ce.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            //Relationships
            builder.HasOne(ce => ce.SavingsPlan)
                .WithMany()
                .HasForeignKey(ce => ce.SavingsPlanId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ce => ce.Withdrawal)
                .WithMany(w => w.CardExpenses)
                .HasForeignKey(ce => ce.WithdrawalId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ce => ce.ExpenseCategory)
                .WithMany(ec => ec.CardExpenses)
                .HasForeignKey(ce => ce.ExpenseCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
