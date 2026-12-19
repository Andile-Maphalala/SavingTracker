namespace SavingTraker.App.Dtos.CRUDs
{
    public class WithdrawalDto
    {
        public int Id { get; set; }
        public int SavingsPlanId { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string? Note { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal Leftover { get; set; }
    }
}
