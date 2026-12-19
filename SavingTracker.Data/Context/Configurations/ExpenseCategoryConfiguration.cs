
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SavingTracker.Data.Models;

namespace SavingTracker.Data.Context
{
    public class ExpenseCategoryConfiguration : IEntityTypeConfiguration<ExpenseCategory>
    {
        public void Configure(EntityTypeBuilder<ExpenseCategory> builder)
        {
            builder.ToTable(nameof(ExpenseCategory));

            //Key
            builder.HasKey(ec => ec.Id);

            //Properties
            builder.Property(ec => ec.Name)
                .IsRequired()
                .HasMaxLength(100);

            //Relationships
            builder.HasMany(ec => ec.CardExpenses)
                .WithOne(ce => ce.ExpenseCategory)
                .HasForeignKey(ce => ce.ExpenseCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
