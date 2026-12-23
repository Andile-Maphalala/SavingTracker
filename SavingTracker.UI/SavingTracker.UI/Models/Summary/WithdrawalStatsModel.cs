namespace SavingTracker.UI.Models.Summary
{
    public class WithdrawalStatsModel
    {
        public int WithdrawalId { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string? Note { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal Leftover { get; set; }
        public int ExpenseCount { get; set; }
        public decimal AverageExpense { get; set; }
        public List<CategorySpendModel> CategoryBreakdown { get; set; } = new List<CategorySpendModel>();
        public List<DailySpendModel> DailySpend { get; set; } = new List<DailySpendModel>();
        public List<TopExpenseModel> TopExpenses { get; set; } = new List<TopExpenseModel>();
    }
}
