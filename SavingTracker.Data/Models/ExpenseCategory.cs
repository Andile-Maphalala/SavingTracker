
namespace SavingTracker.Data.Models
{
    public class ExpenseCategory
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public virtual ICollection<CardExpense> CardExpenses { get; set; }
    }
}
