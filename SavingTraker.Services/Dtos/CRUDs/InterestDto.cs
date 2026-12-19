namespace SavingTraker.App.Dtos.CRUDs
{
    public class InterestDto
    {
        public int Id { get; set; }
        public int SavingsPlanId { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string? Note { get; set; }
        public string? Bank { get; set; }
    }
}
