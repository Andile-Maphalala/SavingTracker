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
        public List<CategorySpendModel> CategoryBreakdown { get; set; } = new List<CategorySpendModel>();
    }
}
