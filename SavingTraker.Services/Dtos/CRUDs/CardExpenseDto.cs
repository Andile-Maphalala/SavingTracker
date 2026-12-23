namespace SavingTraker.App.Dtos.CRUDs
{
    public class CardExpenseDto
    {
        public int Id { get; set; }
        public int SavingsPlanId { get; set; }
        public int? WithdrawalId { get; set; }
        public int ExpenseCategoryId { get; set; }
        public string? ExpenseCategoryName { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime? WithdrawalDate { get; set; }
        public decimal? WithdrawalAmount { get; set; }
    }
}
