namespace SavingTraker.App.Dtos.Summary
{
    public class CashflowPointDto
    {
        public DateTime Month { get; set; }
        public decimal MoneyIn { get; set; }
        public decimal MoneyOut { get; set; }
        public decimal Balance { get; set; }
    }
}
