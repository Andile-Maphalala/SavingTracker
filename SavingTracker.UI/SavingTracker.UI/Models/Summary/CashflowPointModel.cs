namespace SavingTracker.UI.Models.Summary
{
    public class CashflowPointModel
    {
        public DateTime Month { get; set; }
        public decimal MoneyIn { get; set; }
        public decimal MoneyOut { get; set; }
        public decimal Balance { get; set; }
    }
}
