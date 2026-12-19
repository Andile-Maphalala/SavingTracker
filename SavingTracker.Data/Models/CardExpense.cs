
namespace SavingTracker.Data.Models
{
    public class CardExpense
    {
        public int Id { get; set; }
        public int SavingsPlanId { get; set; }
        public int? WithdrawalId { get; set; }
        public int ExpenseCategoryId { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public virtual SavingsPlan SavingsPlan { get; set; }
        public virtual Withdrawal Withdrawal { get; set; }
        public virtual ExpenseCategory ExpenseCategory { get; set; }
    }
}
