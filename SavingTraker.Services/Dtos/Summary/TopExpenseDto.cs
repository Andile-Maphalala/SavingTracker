namespace SavingTraker.App.Dtos.Summary
{
    public class TopExpenseDto
    {
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public string CategoryName { get; set; }
        public decimal Amount { get; set; }
    }
}
